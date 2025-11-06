using ApplicantManagement.Domain;
using ApplicantManagement.Repository.Utility;
using Dapper;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SalePlan.Repository.Services
{
    public class ConsumerService : BackgroundService
    {
        private readonly ConnectionFactory _factory;
        private string NajiBaseApi = "https://najiservice.saipacorp.com";
        public ConsumerService()
        {
            _factory = new ConnectionFactory() { HostName = "localhost" };
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var connection =await _factory.CreateConnectionAsync();
            var channel =await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(queue: "naji_queue", durable: true, exclusive: false, autoDelete: false, arguments: null);

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                var record = JsonConvert.DeserializeObject<Record>(message);

                Console.WriteLine($" [x] Processing {record.NATIONALCODE}");

                await ProcessRecord(record);

                await channel.BasicAckAsync(ea.DeliveryTag, false);
            };

            await channel.BasicConsumeAsync(queue: "naji_queue", autoAck: false, consumer: consumer);

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }

        private async Task ProcessRecord(Record record)
        {
            var result =await CallWebServiceAsync(record);
            using (var connection = new OracleConnection(Connection.Instance.CRMApp))
            {
                var param = new DynamicParameters();
                param.Add(":nationalcode", record.NATIONALCODE);

                string cmd = $@"update crm.checknaji set PELAKLIMIT5= {result} where NATIONALCODE=:nationalcode ";
                await connection.ExecuteAsync(cmd, param);
            }

            Console.WriteLine($"Processing record: {record.NATIONALCODE}");
        }

        public async Task<string> CallWebServiceAsync(Record record)
        {
            var token =await LoginToNaji();
            RestClient client = new RestClient(NajiBaseApi);
            RestRequest request = new RestRequest($"/naji/inquiry2?ncode={record.NATIONALCODE}&plate=0&lic=0&plateLimited5=1", Method.GET);
            request.AddHeader("Authorization", $"Bearer {token.access_token}");

           var res = await client.ExecuteAsync<NajiCheckNationalResponse>(request);

            if (!res.IsSuccessful || !new string[] { "0", "1" }.Contains(res.Data.PlateLimited5))
            {
                //Console.WriteLine(JsonConvert.SerializeObject(res));
                return await CallWebServiceAsync(record);
            }

            return res.Data.PlateLimited5;
        }


        public async Task<NajiLoginResponse> LoginToNaji()
        {
            RestClient client = new RestClient(NajiBaseApi);
            RestRequest request = new RestRequest($"/login", Method.POST);
            request.AddHeader("content-type", "application/x-www-form-urlencoded");
            request.AddParameter("application/x-www-form-urlencoded", $"grant_type=password&Username=CMDep&Password=C401Dep@58", ParameterType.RequestBody);
            var res = await client.ExecuteAsync<NajiLoginResponse>(request);
            return res.Data;
        }

    }

    public class Record
    {
        public string NATIONALCODE { get; set; }
    }
}
