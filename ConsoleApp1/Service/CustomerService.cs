

using Newtonsoft.Json;
using Presentation.Interface;

namespace Presentation.Service;

public class CustomerService (IFileService fileService) : ICustomerService

{
    private readonly List<Customer> _customerList; = []
    private readonly IFileService _fileService;
    private readonly string _FilPath
    public void AddCustomer(Cusomer cusomer)
    {
        _customerList.Add(cusomer);
        string json = JsonConvert.SerializeObject(_customerList);
        _fileService.SaveToFile(_FilPath, "");
    }

    public IEnumerable<Customer> GetCustomers()
    { 
        
    }
}

