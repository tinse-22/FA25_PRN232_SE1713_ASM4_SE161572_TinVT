// See https://aka.ms/new-console-template for more information
using OEMEVWMS.SOAP;

Console.WriteLine("Hello, World!");
IPartItemTinVtSoapService partItemService = new PartItemTinVtSoapServiceClient(PartItemTinVtSoapServiceClient.EndpointConfiguration.BasicHttpBinding_IPartItemTinVtSoapService);
var partItems = await partItemService.GetAllAsync();

if (partItems != null)
{
    foreach (var item in partItems)
    {
        Console.WriteLine($"PartItem ID: {item.PartItemTinVtid}, PartCode: {item.PartCode}, PartName: {item.PartName}");
    }
}