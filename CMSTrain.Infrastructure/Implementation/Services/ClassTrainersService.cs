using CMSTrain.Helper;
using CMSTrain.Domain.Common;
using CMSTrain.Domain.Entities;
using CMSTrain.Application.DTOs.Count;
using CMSTrain.Application.Exceptions;
using CMSTrain.Application.Common.User;
using CMSTrain.Domain.Entities.Identity;
using CMSTrain.Application.DTOs.Training;
using CMSTrain.Application.DTOs.ClassTrainers;
using CMSTrain.Application.Interfaces.Services;
using CMSTrain.Application.Interfaces.Repositories.Base;

namespace CMSTrain.Infrastructure.Implementation.Services;

public class ClassTrainersService(IGenericRepository genericRepository, ICurrentUserService userService)
    : IClassTrainersService
{
    public List<GetTrainersDto> GetAllActiveTrainers(int pageNumber, int pageSize, out int rowCount)
    {
        var trainerRole =
            genericRepository.Get<Role>(x =>
                x.Name == Constants.Roles.Trainer).ToList();

        var trainerUserIds =
            genericRepository.GetPagedResult<UserRoles>(pageNumber, pageSize, out rowCount,
                x => trainerRole.Select(z => z.Id).Contains(x.RoleId)).ToList();

        var users =
            genericRepository.Get<User>(x =>
                trainerUserIds.Select(z => z.UserId).Contains(x.Id) && x.IsActive);

        return users.Select(x => new GetTrainersDto()
        {
            Id = x.Id,
            EmailAddress = x.Email ?? "",
            PhoneNumber = x.PhoneNumber ?? "",
            Name = x.Name,
            Username = x.UserName ?? "",
            ImageUrl = x.ImageURL
        }).ToList();
    }

    public List<GetTrainersDto> GetAllActiveTrainers()
    {
        var trainerRole =
            genericRepository.GetFirstOrDefault<Role>(x =>
                x.Name == Constants.Roles.Trainer)
            ?? throw new NotFoundException("The following role has not been registered to our system.");

        var trainerUserIds =
            genericRepository.Get<UserRoles>(x =>
                x.RoleId == trainerRole.Id).ToList();

        var users =
            genericRepository.Get<User>(x =>
                trainerUserIds.Select(z => z.UserId).Contains(x.Id) && x.IsActive);

        return users.Select(x => new GetTrainersDto()
        {
            Id = x.Id,
            EmailAddress = x.Email ?? "",
            PhoneNumber = x.PhoneNumber ?? "",
            Name = x.Name,
            Username = x.UserName ?? "",
            ImageUrl = x.ImageURL
        }).ToList();
    }

    public List<GetTrainingDto> GetAllAvailableTrainingsForTrainers(int pageNumber, int pageSize, out int rowCount,
        string? search = null)
    {
        var trainerId = userService.GetUserId;

        var trainer = genericRepository.GetById<User>(trainerId) ??
                      throw new NotFoundException("The following trainer has not been registered to our system");

        var assignedClasses = genericRepository.Get<ClassTrainer>(x =>
            x.TrainerId == trainer.Id).ToList();

        var classes = genericRepository.Get<Class>(x =>
            assignedClasses.Select(z => z.ClassId).Contains(x.Id)).ToList();

        var trainings = genericRepository.GetPagedResult<Training>(pageNumber, pageSize, out rowCount,
            x =>
                !classes.Select(z => z.TrainingId).Contains(x.Id) &&
                x.EndDate >= DateOnly.FromDateTime(DateTime.Now) &&
                (string.IsNullOrEmpty(search) || x.Title.ToLower().Contains(search.ToLower())) && x.IsActive).ToList();

        return trainings.Select(x => new GetTrainingDto
        {
            Id = x.Id,
            Description = x.Description,
            ImageUrl = x.ImageUrl,
            Title = x.Title,
            LocationDetails = x.LocationDetails,
            Latitude = x.Latitude ?? 0m,
            Longitude = x.Longitude ?? 0m,
            StartDate = x.StartDate.ToFormattedDate(),
            EndDate = x.EndDate.ToFormattedDate(),
            TrainingFormatId = x.TrainingFormatId,
            TrainingFormat = genericRepository.GetById<TrainingFormat>(x.TrainingFormatId)!.Name,
            IsActive = x.IsActive,
            AssignedTrainers = GetAssignedTrainingsTrainers(x.Id)
        }).ToList();
    }

    public List<GetTrainingDto> GetAllAvailableTrainingsForTrainers(string? search = null)
    {
        var trainerId = userService.GetUserId;

        var trainer = genericRepository.GetById<User>(trainerId) ??
                      throw new NotFoundException("The following trainer has not been registered to our system");

        var assignedClasses = genericRepository.Get<ClassTrainer>(x =>
            x.TrainerId == trainer.Id).ToList();

        var classes = genericRepository.Get<Class>(x =>
            assignedClasses.Select(z => z.ClassId).Contains(x.Id)).ToList();

        var trainings = genericRepository.Get<Training>(x =>
            !classes.Select(z => z.TrainingId).Contains(x.Id) &&
            x.EndDate >= DateOnly.FromDateTime(DateTime.Now) &&
            (string.IsNullOrEmpty(search) || x.Title.ToLower().Contains(search.ToLower())) && x.IsActive).ToList();

        return trainings.Select(x => new GetTrainingDto()
        {
            Id = x.Id,
            Description = x.Description,
            ImageUrl = x.ImageUrl,
            Title = x.Title,
            LocationDetails = x.LocationDetails,
            Latitude = x.Latitude ?? 0m,
            Longitude = x.Longitude ?? 0m,
            StartDate = x.StartDate.ToFormattedDate(),
            EndDate = x.EndDate.ToFormattedDate(),
            TrainingFormatId = x.TrainingFormatId,
            TrainingFormat = genericRepository.GetById<TrainingFormat>(x.TrainingFormatId)!.Name,
            IsActive = x.IsActive,
            AssignedTrainers = GetAssignedTrainingsTrainers(x.Id)
        }).ToList();
    }

    public AvailableTrainingCountDto GetAllAvailableTrainingCountForTrainers()
    {
        var trainerId = userService.GetUserId;

        var trainer = genericRepository.GetById<User>(trainerId) ??
                      throw new NotFoundException("The following trainer has not been registered to our system");

        var assignedClasses = genericRepository.Get<ClassTrainer>(x =>
            x.TrainerId == trainer.Id).ToList();

        var classes = genericRepository.Get<Class>(x =>
            assignedClasses.Select(z => z.ClassId).Contains(x.Id)).ToList();

        return new AvailableTrainingCountDto()
        {
            AvailableCount = genericRepository.GetCount<Training>(x =>
                !classes.Select(z =>
                    z.TrainingId).Contains(x.Id) && x.EndDate >= DateOnly.FromDateTime(DateTime.Now) && x.IsActive)
        };
    }

    public List<GetAssignedTrainingsDto> GetAllAssignedTrainingsForTrainers(int statusAction, int pageNumber,
        int pageSize, out int rowCount, string? search = null)
    {
        var trainerId = userService.GetUserId;

        var trainer = genericRepository.GetById<User>(trainerId) ??
                      throw new NotFoundException("The following trainer has not been registered to our system");

        var assignedClasses = genericRepository.Get<ClassTrainer>(x =>
            x.TrainerId == trainer.Id).ToList();

        var classes = genericRepository.Get<Class>(x =>
            assignedClasses.Select(z => z.ClassId).Contains(x.Id)).ToList();

        var trainings = statusAction switch
        {
            Constants.StatusAction.All => genericRepository.GetPagedResult<Training>(pageNumber, pageSize, out rowCount,
                x => classes.Select(z => z.TrainingId).Contains(x.Id) &&
                     (string.IsNullOrEmpty(search) || x.Title.ToLower().Contains(search.ToLower())) && x.IsActive).ToList(),
            Constants.StatusAction.Expired => genericRepository.GetPagedResult<Training>(pageNumber, pageSize,
                out rowCount,
                x => classes.Select(z => z.TrainingId).Contains(x.Id) &&
                     x.EndDate <= DateOnly.FromDateTime(DateTime.Now) &&
                     (string.IsNullOrEmpty(search) || x.Title.ToLower().Contains(search.ToLower())) && x.IsActive).ToList(),
            Constants.StatusAction.Available => genericRepository.GetPagedResult<Training>(pageNumber, pageSize,
                out rowCount,
                x => classes.Select(z => z.TrainingId).Contains(x.Id) &&
                     x.EndDate >= DateOnly.FromDateTime(DateTime.Now) &&
                     (string.IsNullOrEmpty(search) || x.Title.ToLower().Contains(search.ToLower())) && x.IsActive).ToList(),
            _ => throw new ArgumentOutOfRangeException(nameof(statusAction), statusAction, null)
        };

        var result = new List<GetAssignedTrainingsDto>();

        foreach (var training in trainings)
        {
            var trainingClasses = genericRepository.Get<Class>(x => x.TrainingId == training.Id).ToList();

            var classTrainers = genericRepository.Get<ClassTrainer>(x =>
                trainingClasses.Select(z => z.Id).Contains(x.ClassId) && x.TrainerId == trainer.Id).ToList();

            var trainingAssignedClasses = genericRepository.Get<Class>(x =>
                classTrainers.Select(z => z.ClassId).Contains(x.Id)).ToList();

            var nextClass = trainingAssignedClasses.Where(x =>
                x.Date >= DateOnly.FromDateTime(DateTime.UtcNow) && x.StartTime > DateTime.Now.TimeOfDay).ToList();

            var nextClassDetails = nextClass.Count != 0
                ? nextClass.MinBy(x => new { x.Date, x.StartTime })
                : null;

            result.Add(new GetAssignedTrainingsDto()
            {
                Id = training.Id,
                Description = training.Description,
                LocationDetails = training.LocationDetails,
                Latitude = training.Latitude ?? 0m,
                Longitude = training.Longitude ?? 0m,
                StartDate = training.StartDate.ToFormattedDate(),
                EndDate = training.EndDate.ToFormattedDate(),
                ImageUrl = training.ImageUrl,
                TrainingFormatId = training.TrainingFormatId,
                TrainingFormat = genericRepository.GetById<TrainingFormat>(training.TrainingFormatId)?.Name ??
                                 throw new NotFoundException("The following training format could not be found."),
                IsActive = training.IsActive,
                Title = training.Title,
                AssignedClasses = trainingAssignedClasses.Count,
                NextClassDate = nextClassDetails != null
                    ? nextClassDetails.Date.ToFormattedDate()
                    : "No Upcoming Classes",
                AssignedTrainers = GetAssignedTrainingsTrainers(training.Id)
            });
        }

        return result;
    }

    public List<GetAssignedTrainingsDto> GetAllAssignedTrainingsForTrainers(int statusAction, string? search = null)
    {
        var trainerId = userService.GetUserId;

        var trainer = genericRepository.GetById<User>(trainerId) ??
                      throw new NotFoundException("The following trainer has not been registered to our system");

        var assignedClasses = genericRepository.Get<ClassTrainer>(x =>
            x.TrainerId == trainer.Id).ToList();

        var classes = genericRepository.Get<Class>(x =>
            assignedClasses.Select(z => z.ClassId).Contains(x.Id)).ToList();

        var trainings = statusAction switch
        {
            Constants.StatusAction.All => genericRepository.Get<Training>(x =>
                classes.Select(z => z.TrainingId).Contains(x.Id) &&
                (string.IsNullOrEmpty(search) || x.Title.ToLower().Contains(search.ToLower())) && x.IsActive).ToList(),
            Constants.StatusAction.Expired => genericRepository.Get<Training>(x =>
                classes.Select(z => z.TrainingId).Contains(x.Id) && x.EndDate <= DateOnly.FromDateTime(DateTime.Now) &&
                (string.IsNullOrEmpty(search) || x.Title.ToLower().Contains(search.ToLower())) && x.IsActive).ToList(),
            Constants.StatusAction.Available => genericRepository.Get<Training>(x =>
                classes.Select(z => z.TrainingId).Contains(x.Id) && x.EndDate >= DateOnly.FromDateTime(DateTime.Now) &&
                (string.IsNullOrEmpty(search) || x.Title.ToLower().Contains(search.ToLower())) && x.IsActive).ToList(),
            _ => throw new ArgumentOutOfRangeException(nameof(statusAction), statusAction, null)
        };

        var result = new List<GetAssignedTrainingsDto>();

        foreach (var training in trainings)
        {
            var trainingClasses = genericRepository.Get<Class>(x => x.TrainingId == training.Id).ToList();

            var classTrainers = genericRepository.Get<ClassTrainer>(x =>
                trainingClasses.Select(z => z.Id).Contains(x.ClassId)).ToList();

            var trainingAssignedClasses = genericRepository.Get<Class>(x =>
                classTrainers.Select(z => z.ClassId).Contains(x.Id)).ToList();

            var nextClass = trainingAssignedClasses.Where(x =>
                x.Date >= DateOnly.FromDateTime(DateTime.UtcNow) && x.StartTime > DateTime.Now.TimeOfDay).ToList();

            var nextClassDetails = nextClass.Count != 0
                ? nextClass.MinBy(x => new { x.Date, x.StartTime })
                : null;

            result.Add(new GetAssignedTrainingsDto()
            {
                Id = training.Id,
                Description = training.Description,
                LocationDetails = training.LocationDetails,
                Latitude = training.Latitude ?? 0m,
                Longitude = training.Longitude ?? 0m,
                StartDate = training.StartDate.ToFormattedDate(),
                EndDate = training.EndDate.ToFormattedDate(),
                ImageUrl = training.ImageUrl,
                TrainingFormatId = training.TrainingFormatId,
                TrainingFormat = genericRepository.GetById<TrainingFormat>(training.TrainingFormatId)?.Name ??
                                 throw new NotFoundException("The following training format could not be found."),
                IsActive = training.IsActive,
                Title = training.Title,
                AssignedClasses = trainingAssignedClasses.Count,
                NextClassDate = nextClassDetails != null
                    ? nextClassDetails.Date.ToFormattedDate()
                    : "No Upcoming Classes",
                AssignedTrainers = GetAssignedTrainingsTrainers(training.Id)
            });
        }

        return result;
    }

    public AssignedTrainingCountDto GetAllAssignedTrainingCountForTrainers()
    {
        var trainerId = userService.GetUserId;

        var trainer = genericRepository.GetById<User>(trainerId) ??
                      throw new NotFoundException("The following trainer has not been registered to our system");

        var assignedClasses = genericRepository.Get<ClassTrainer>(x =>
            x.TrainerId == trainer.Id).ToList();

        var classes = genericRepository.Get<Class>(x =>
            assignedClasses.Select(z => z.ClassId).Contains(x.Id)).ToList();

        return new AssignedTrainingCountDto()
        {
            AllCount = genericRepository.GetCount<Training>(x =>
                classes.Select(z => z.TrainingId).Contains(x.Id) && x.IsActive),
            AvailableCount = genericRepository.GetCount<Training>(x =>
                classes.Select(z => z.TrainingId).Contains(x.Id) && x.EndDate >= DateOnly.FromDateTime(DateTime.Now) && x.IsActive),
            ExpiredCount = genericRepository.GetCount<Training>(x =>
                classes.Select(z => z.TrainingId).Contains(x.Id) && x.EndDate < DateOnly.FromDateTime(DateTime.Now) && x.IsActive)
        };
    }

    public List<GetAssignedTrainersDto> GetAllTrainersForTraining(Guid trainingId, int pageNumber, int pageSize,
        out int rowCount, string? search = null)
    {
        var training = genericRepository.GetById<Training>(trainingId)
                       ?? throw new NotFoundException("The respective training could not be found.");

        var classes = genericRepository.Get<Class>(x => x.TrainingId == training.Id).ToList();

        var classTrainers = genericRepository
            .GetPagedResult<ClassTrainer>(pageNumber, pageSize, out rowCount,
                x => classes.Select(z => z.Id).Contains(x.ClassId)).ToList().DistinctBy(x => x.TrainerId);

        var result = new List<GetAssignedTrainersDto>();

        foreach (var classTrainer in classTrainers)
        {
            var trainer = genericRepository.GetById<User>(classTrainer.TrainerId)
                          ?? throw new NotFoundException(
                              "The following trainer has not been registered to our system.");

            if (!string.IsNullOrEmpty(search) && (!trainer.Name.ToLower().Contains(search.ToLower()) ||
                                                  (trainer.Email != null &&
                                                   !trainer.Email.ToLower().Contains(search.ToLower())) ||
                                                  (trainer.PhoneNumber != null && !trainer.PhoneNumber.ToLower()
                                                      .Contains(search.ToLower()))))
            {
                continue;
            }

            result.Add(new GetAssignedTrainersDto()
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Username = trainer.UserName ?? "",
                EmailAddress = trainer.Email ?? "",
                ImageUrl = trainer.ImageURL,
                PhoneNumber = trainer.PhoneNumber ?? "",
                AssignedBy = trainer.Name,
                AssignedDate = classTrainer.CreatedAt.ToFormattedDateTime()
            });
        }

        return result;
    }

    public List<GetAssignedTrainersDto> GetAllTrainersForTraining(Guid trainingId, string? search = null)
    {
        var training = genericRepository.GetById<Training>(trainingId)
                       ?? throw new NotFoundException("The respective training could not be found");

        var classes = genericRepository.Get<Class>(x => x.TrainingId == training.Id).ToList();

        var classTrainers =
            genericRepository.Get<ClassTrainer>(x =>
                classes.Select(z => z.Id).Contains(x.ClassId)).DistinctBy(x => x.TrainerId).ToList();

        var result = new List<GetAssignedTrainersDto>();

        foreach (var classTrainer in classTrainers)
        {
            var trainer = genericRepository.GetById<User>(classTrainer.TrainerId)
                          ?? throw new NotFoundException(
                              "The following trainer has not been registered to our system.");

            result.Add(new GetAssignedTrainersDto()
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Username = trainer.UserName ?? "",
                EmailAddress = trainer.Email ?? "",
                ImageUrl = trainer.ImageURL,
                PhoneNumber = trainer.PhoneNumber ?? "",
                AssignedBy = trainer.Name,
                AssignedDate = classTrainer.CreatedAt.ToFormattedDateTime(),
            });
        }

        return result;
    }

    public List<GetAssignedTrainersDto> GetAllTrainersForClass(Guid classId, int pageNumber, int pageSize,
        out int rowCount, string? search = null)
    {
        var @class = genericRepository.GetById<Class>(classId)
                     ?? throw new NotFoundException("The respective class could not be found.");

        var classTrainers =
            genericRepository.GetPagedResult<ClassTrainer>(pageNumber, pageSize, out rowCount,
                x => x.ClassId == @class.Id).ToList();

        var result = new List<GetAssignedTrainersDto>();

        foreach (var classTrainer in classTrainers)
        {
            var trainer = genericRepository.GetById<User>(classTrainer.TrainerId)
                          ?? throw new NotFoundException(
                              "The following trainer has not been registered to our system.");

            if (!string.IsNullOrEmpty(search) && (!trainer.Name.ToLower().Contains(search.ToLower()) ||
                                                  (trainer.Email != null &&
                                                   !trainer.Email.ToLower().Contains(search.ToLower())) ||
                                                  (trainer.PhoneNumber != null && !trainer.PhoneNumber.ToLower()
                                                      .Contains(search.ToLower()))))
            {
                continue;
            }

            result.Add(new GetAssignedTrainersDto()
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Username = trainer.UserName ?? "",
                EmailAddress = trainer.Email ?? "",
                ImageUrl = trainer.ImageURL,
                PhoneNumber = trainer.PhoneNumber ?? "",
                AssignedBy = trainer.Name,
                AssignedDate = classTrainer.CreatedAt.ToFormattedDateTime()
            });
        }

        return result;
    }

    public List<GetAssignedTrainersDto> GetAllTrainersForClass(Guid classId, string? search = null)
    {
        var @class = genericRepository.GetById<Class>(classId)
                     ?? throw new NotFoundException("The respective class could not be found.");

        var classTrainers =
            genericRepository.Get<ClassTrainer>(x =>
                x.ClassId == @class.Id).ToList();

        var result = new List<GetAssignedTrainersDto>();

        foreach (var classTrainer in classTrainers)
        {
            var trainer = genericRepository.GetById<User>(classTrainer.TrainerId)
                          ?? throw new NotFoundException(
                              "The following trainer has not been registered to our system.");

            result.Add(new GetAssignedTrainersDto()
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Username = trainer.UserName ?? "",
                EmailAddress = trainer.Email ?? "",
                ImageUrl = trainer.ImageURL,
                PhoneNumber = trainer.PhoneNumber ?? "",
                AssignedBy = trainer.Name,
                AssignedDate = classTrainer.CreatedAt.ToFormattedDateTime()
            });
        }

        return result;
    }

    public void AssignTrainersToClass(AssignTrainersDto trainingAssignment)
    {
        var @class = genericRepository.GetById<Class>(trainingAssignment.ClassId)
                     ?? throw new NotFoundException("The respective class could not be found.");

        var assignedTrainers = genericRepository.Get<ClassTrainer>(t => t.ClassId == @class.Id).ToList();

        if (assignedTrainers.Any())
        {
            genericRepository.RemoveMultipleEntity(assignedTrainers);
        }

        var trainingTrainerModel = trainingAssignment.TrainerIds.Select(trainerId => new ClassTrainer()
        {
            ClassId = @class.Id,
            TrainerId = trainerId,
        }).ToList();

        genericRepository.AddMultipleEntity(trainingTrainerModel);
    }

    private GetAssignedTrainingsTrainersDto GetAssignedTrainingsTrainers(Guid trainingId)
    {
        var training = genericRepository.GetById<Training>(trainingId)
                       ?? throw new NotFoundException("The following training was not found.");

        var classes = genericRepository.Get<Class>(x => x.TrainingId == training.Id).ToList();

        var classTrainers = genericRepository.Get<ClassTrainer>(x => classes.Select(z => z.Id).Contains(x.ClassId))
            .ToList();

        var trainers = genericRepository.Get<User>(x => classTrainers.Select(z => z.TrainerId).Contains(x.Id)).ToList();

        var trainersList = trainers.Select(trainersDetails => new GetTrainersDto()
        {
            Id = trainersDetails.Id,
            Name = trainersDetails.Name,
            ImageUrl = trainersDetails.ImageURL,
            Username = trainersDetails.UserName ?? string.Empty,
            EmailAddress = trainersDetails.Email ?? string.Empty,
            PhoneNumber = trainersDetails.PhoneNumber ?? string.Empty,
        }).ToList();

        var classCount = classes.Count switch
        {
            0 => "No classes assigned",
            1 => "1 Class",
            _ => $"{classes.Count - 1}+ Classes"
        };

        return new GetAssignedTrainingsTrainersDto()
        {
            Trainers = trainersList,
            ClassCount = classCount
        };
    }
}