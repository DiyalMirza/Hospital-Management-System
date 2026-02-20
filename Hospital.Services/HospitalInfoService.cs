using Hospital.Models;
using Hospital.Repositories.Implementations;
using Hospital.Repositories.Interfaces;
using Hospital.Utilities;
using Hospital.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Services
{
    public class HospitalInfoService : IHospitalInfo
    {
        private IUnitofWork _unitofWork;

        public HospitalInfoService(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;
        }

        public void DeleteHospitalInfo(int id)
        {
            var model = _unitofWork.GenericRepository<HospitalInfo>().GetById(id);
            _unitofWork.GenericRepository<HospitalInfo>().Delete(model);
            _unitofWork.Save();
        }

        public PagedResult<HospitalInfoViewModel> GetAll(int pageNumber, int pageSize)
        {
            var vm = new HospitalInfoViewModel();
            int totalCount;
            List<HospitalInfoViewModel> vmList = new List<HospitalInfoViewModel>();

            try
            {
                int excludeRecords = (pageSize * pageNumber) - pageSize;

                // Get paginated data
                var modelList = _unitofWork.GenericRepository<HospitalInfo>()
                    .GetAll()
                    .Skip(excludeRecords)
                    .Take(pageSize)
                    .ToList();

                // Get total count
                totalCount = _unitofWork.GenericRepository<HospitalInfo>()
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

            var result = new PagedResult<HospitalInfoViewModel>
            {
                Data = vmList,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return result;
        }

        public HospitalInfoViewModel GetHospitalById(int HospitalId)
        {
            var model = _unitofWork.GenericRepository<HospitalInfo>().GetById(HospitalId);
            var vm = new HospitalInfoViewModel(model);
            return vm;
        }

        public void InsertHospitalInfo(HospitalInfoViewModel hospitalInfo)
        {
            // Convert ViewModel to Model
            var model = new HospitalInfoViewModel().ConvertViewModel(hospitalInfo);

            // Add the new model to the database
            _unitofWork.GenericRepository<HospitalInfo>().Add(model);

            // Save to database
            _unitofWork.Save();
        }

        public void UpdateHospitalInfo(HospitalInfoViewModel hospitalInfo)
        {
            // Get the entity from the database using the ID
            var model = new HospitalInfoViewModel().ConvertViewModel(hospitalInfo);
            var ModelById = _unitofWork.GenericRepository<HospitalInfo>()
                                       .GetById(model.Id);

            // Update the entity fields
            ModelById.Name = hospitalInfo.Name;
            ModelById.City = hospitalInfo.City;
            ModelById.PinCode = hospitalInfo.PinCode;
            ModelById.Country = hospitalInfo.Country;

            // Save changes
            _unitofWork.GenericRepository<HospitalInfo>().Update(ModelById);
            _unitofWork.Save();
            
        }

        private List<HospitalInfoViewModel> ConvertModelToViewModelList(List<HospitalInfo> modelList)
        {
            return modelList.Select(x => new HospitalInfoViewModel(x)).ToList();
        }


    }
}
