using Hospital.Models;
using Hospital.Repositories.Interfaces;
using Hospital.Utilities;
using Hospital.ViewModels;

namespace Hospital.Services
{
    public class ContactService : IContactService
    {
        private IUnitofWork _unitofWork;

        public ContactService(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;
        }

        public void DeleteContact(int id)
        {
            var model = _unitofWork.GenericRepository<Contact>().GetById(id);
            _unitofWork.GenericRepository<Contact>().Delete(model);
            _unitofWork.Save();
        }


        public PagedResult<ContactViewModel> GetAll(int pageNumber, int pageSize)
        {
            var vm = new ContactViewModel();
            int totalCount;
            List<ContactViewModel> vmList = new List<ContactViewModel>();

            try
            {
                int excludeRecords = (pageSize * pageNumber) - pageSize;

                // Get paginated data
                var modelList = _unitofWork.GenericRepository<Contact>()
                    .GetAll()
                    .Skip(excludeRecords)
                    .Take(pageSize)
                    .ToList();

                // Get total count
                totalCount = _unitofWork.GenericRepository<Contact>()
                    .GetAll()
                    .ToList()
                    .Count();

                // Convert models to view models
                vmList = ConvertModelToViewModelList(modelList);
            }

            catch (Exception)
            {
                // Log exception if needed
                // You could also return an empty list or rethrow
                throw;
            }

            var result = new PagedResult<ContactViewModel>
            {
                Data = vmList,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return result;
        }

        public ContactViewModel GetContactById(int ContactId)
        {
            var model = _unitofWork.GenericRepository<Contact>().GetById(ContactId);
            var vm = new ContactViewModel(model);
            return vm;
        }

        public void InsertContact(ContactViewModel Contact)
        {
            // Convert ViewModel to Model
            var model = new ContactViewModel().ConvertViewModel(Contact);

            // Add the new model to the database
            _unitofWork.GenericRepository<Contact>().Add(model);

            // Save to database
            _unitofWork.Save();
        }

        public void UpdateContact(ContactViewModel Contact)
        {
            // Get the entity from the database using the ID
            var model = new ContactViewModel().ConvertViewModel(Contact);
            var ModelById = _unitofWork.GenericRepository<Contact>()
                                       .GetById(model.Id);

            // Update the entity fields
            ModelById.Phone = Contact.Phone;
            ModelById.Email = Contact.Email;
            ModelById.HospitalId = Contact.HospitalInfoId;

            // Save changes
            _unitofWork.GenericRepository<Contact>().Update(ModelById);
            _unitofWork.Save();
            
        }

        private List<ContactViewModel> ConvertModelToViewModelList(List<Contact> modelList)
        {
            return modelList.Select(x => new ContactViewModel(x)).ToList();
        }


    }
}
