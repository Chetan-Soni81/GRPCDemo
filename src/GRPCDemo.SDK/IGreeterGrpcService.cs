using Grpc.Core;
using GRPCDemo.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRPCDemo.SDK
{
    public interface IGreeterGrpcService
    {
        Task<string> SayHelloAsync(string name, CancellationToken cancellationToken);
    }

    public class GreeterGrpcService : IGreeterGrpcService
    {
        private readonly Greeter.GreeterClient _grpcClient;
        public GreeterGrpcService(Greeter.GreeterClient greeterClient)
        {
            this._grpcClient = greeterClient;
        }
        public async Task<string> SayHelloAsync(string name, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _grpcClient.SayHelloAsync(new HelloRequest { Name = name }, cancellationToken: cancellationToken);

                return result.Message;
            }
            catch (RpcException ex)
            {
                throw ex;
            }
        }
    }
}