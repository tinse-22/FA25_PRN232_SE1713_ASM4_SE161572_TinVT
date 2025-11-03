using OEMEVWMS.Services.TinVT;
using OEMEVWMS.SOAPService.TinVT.SoapModels;
using System.ServiceModel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OEMEVWMS.SOAPService.TinVT.SoapServices
{
    [ServiceContract(Namespace = "http://oemevwms.tinvt/services/2024/01")]
    public interface IPartItemTinVtSoapService
    {
        [OperationContract]
        Task<List<PartItemTinVt>> GetAllAsync();
        [OperationContract]
        Task<PartItemTinVt> GetByIdAsync(int id);

        [OperationContract]
        Task<int> CreateAsync(PartItemTinVt partItem);
        [OperationContract]
        Task<int> UpdateAsync(PartItemTinVt partItem);
        [OperationContract]
        Task<int> DeleteAsync(int id);
    }
    public class PartItemTinVtSoapService : IPartItemTinVtSoapService
    {
        private readonly IServiceProviders _serviceProviders;

        public PartItemTinVtSoapService(IServiceProviders serviceProviders)
        {
            _serviceProviders = serviceProviders;
        }
        public async Task<List<PartItemTinVt>> GetAllAsync()
        {

            try
            {
                var partItems = await _serviceProviders.PartItemTinVtService.GetAllAsync();
                var opt = new JsonSerializerOptions() { ReferenceHandler = ReferenceHandler.IgnoreCycles, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
                var partItemsJsonString = JsonSerializer.Serialize(partItems, opt);
                var result = JsonSerializer.Deserialize<List<PartItemTinVt>>(partItemsJsonString, opt);
                return result;


            }
            catch (Exception)
            {

                throw;
            }
        }
       
        public async Task<PartItemTinVt> GetByIdAsync(int id)
        {
            try
            {
                var partItem = await _serviceProviders.PartItemTinVtService.GetByIdAsync(id);
                var opt = new JsonSerializerOptions() { ReferenceHandler = ReferenceHandler.IgnoreCycles, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
                var partItemJsonString = JsonSerializer.Serialize(partItem, opt);
                var result = JsonSerializer.Deserialize<PartItemTinVt>(partItemJsonString, opt);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                var result = await _serviceProviders.PartItemTinVtService.DeleteAsync(id);
                return result ? 1 : 0;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> CreateAsync(PartItemTinVt partItem)
        {
            try
            {
                var opt = new JsonSerializerOptions() { ReferenceHandler = ReferenceHandler.IgnoreCycles, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
                var partItemJsonString = JsonSerializer.Serialize(partItem, opt);
                var repositoryPartItem = JsonSerializer.Deserialize<Repositories.TinVT.Models.PartItemTinVt>(partItemJsonString, opt);
                var result = await _serviceProviders.PartItemTinVtService.CreateAsync(repositoryPartItem);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(PartItemTinVt partItem)
        {
            try
            {
                var opt = new JsonSerializerOptions() { ReferenceHandler = ReferenceHandler.IgnoreCycles, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
                var partItemJsonString = JsonSerializer.Serialize(partItem, opt);
                var repositoryPartItem = JsonSerializer.Deserialize<Repositories.TinVT.Models.PartItemTinVt>(partItemJsonString, opt);
                var result = await _serviceProviders.PartItemTinVtService.UpdateAsync(repositoryPartItem);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
