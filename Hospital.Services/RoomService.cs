using cloudscribe.Pagination.Models; // ✅ Use Cloudscribe's model
using Hospital.Models;
using Hospital.Repositories.Interfaces;
// using Hospital.Utilities;
using Hospital.ViewModels;
using System.Runtime.Intrinsics.X86;



//(unitofwork + viewmodel + repo) = service layer
namespace Hospital.Services
{
    public class RoomService : IRoomService
    {
        private IUnitofWork _unitofWork;







        //Constructor for _unitofWork
        public RoomService(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;  //encapsulation
        }




        public void DeleteRoom(int id)
        {

            var model = _unitofWork.GenericRepository<Room>().GetById(id);

            if (model == null)
            {
                throw new Exception("Room not found.");
            }
            _unitofWork.GenericRepository<Room>().Delete(model);
            _unitofWork.Save();
        }



        //Retrieves a paginated list of rooms and converts them to RoomViewModel objects.
        public PagedResult<RoomViewModel> GetAll(int pageNumber, int pageSize)
        {
            var vm = new RoomViewModel();
            int totalCount;
            List<RoomViewModel> vmList = new List<RoomViewModel>();

            try
            {
                int excludeRecords = (pageSize * pageNumber) - pageSize;

                // Get paginated data
                var modelList = _unitofWork.GenericRepository<Room>()
                    .GetAll(includeProperties:"Hospital")
                    .Skip(excludeRecords)
                    .Take(pageSize)
                    .ToList();

                // Get total count
                totalCount = _unitofWork.GenericRepository<Room>()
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

            var result = new PagedResult<RoomViewModel>
            {
                Data = vmList,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return result;
        }


        private List<RoomViewModel> ConvertModelToViewModelList(List<Room> modelList)
        {
            return modelList.Select(x => new RoomViewModel(x)).ToList();
        }




        //Retrieves a specific room by ID and returns it as a RoomViewModel.
        public RoomViewModel GetRoomById(int RoomId)
        {
            var model = _unitofWork.GenericRepository<Room>().GetById(RoomId);   //-> using repo layer
            var vm = new RoomViewModel(model);  //-> using viewmodel layer
            return vm;
        }

        public void InsertRoom(RoomViewModel Room)
        {
            // Convert ViewModel to Model
            var model = new RoomViewModel().ConvertViewModel(Room);

            // Add the new model to the database
            _unitofWork.GenericRepository<Room>().Add(model);

            // Save to database
            _unitofWork.Save();
        }

        public void UpdateRoom(RoomViewModel Room)
        {

            
            // Get the entity from the database using the ID
            var model = new RoomViewModel().ConvertViewModel(Room);
            var ModelById = _unitofWork.GenericRepository<Room>()
                                       .GetById(model.Id);

            if (ModelById == null)
            {
                throw new Exception("Room not found for update.");
            }

            // Update the entity fields
            ModelById.Type = Room.Type;
            ModelById.RoomNumber = Room.RoomNumber;
            ModelById.Status = Room.Status;
            ModelById.HospitalId = Room.HospitalInfoId;

            // Save changes
            _unitofWork.GenericRepository<Room>().Update(ModelById);
            _unitofWork.Save();
            
        }

        


    }
}



//This RoomService class handles CRUD operations and pagination for Room entities in the hospital system:

//DeleteRoom: Deletes a room by ID after ensuring it exists.

//GetAll: Retrieves a paginated list of rooms and converts them to RoomViewModel objects.

//GetRoomById: Retrieves a specific room by ID and returns it as a RoomViewModel.

//InsertRoom: Converts a RoomViewModel to a Room model and inserts it into the database.

//UpdateRoom: Updates an existing room by mapping changes from a RoomViewModel to the database entity.

//ConvertModelToViewModelList: Converts a list of Room models to RoomViewModel objects.







//Why we use _unitOfWork (the private field):

//We need to keep track of the UnitOfWork instance:

//The _unitOfWork is a private field in the RoomService class, and we need to use it across multiple methods (like DeleteRoom, InsertRoom, etc.).

//So, we store it in a variable (_unitOfWork) so that the class can use it anytime, in any method.

//We are injecting IUnitOfWork:

//When we create a RoomService object, we inject (pass) the IUnitOfWork into the class via the constructor.

//We save that injected IUnitOfWork into the _unitOfWork field, which allows the whole RoomService class to use it.

//Encapsulation:

//The private _unitOfWork means that only the RoomService class can access and use it. No one else can modify it, which keeps the class safe and organized.