using OEMEVWMS.SOAPUI.TinVT.Models;
using System.ServiceModel;

namespace OEMEVWMS.SOAPUI.TinVT.Services
{
    [ServiceContract]
    public interface IPartItemSoapService
    {
        [OperationContract]
        Task<ServiceResponse<List<PartItemDto>>> GetAllPartItems();

        [OperationContract]
        Task<ServiceResponse<PartItemDto>> GetPartItemById(int id);

        [OperationContract]
        Task<ServiceResponse<int>> CreatePartItem(PartItemCreateRequest request);

        [OperationContract]
        Task<ServiceResponse<bool>> UpdatePartItem(PartItemUpdateRequest request);

        [OperationContract]
        Task<ServiceResponse<bool>> DeletePartItem(int id);
    }
}
