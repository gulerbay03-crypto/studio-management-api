using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

public class CatalogService(IStudioRepository repository)
{
    public void Save(Catalog kind, int? id, string name)
    {
        if (id.HasValue) Ensure(kind, id.Value);
        var trimmed = name.Trim();
        if (trimmed.Length is < 1 or > 100) throw new ValidationException("Ad 1-100 karakter olmalıdır.");
        repository.SaveItem(kind, id, trimmed);
    }

    public void Delete(Catalog kind, int id)
    {
        Ensure(kind, id);
        var used = repository.GetSessions().Any(x => id == kind switch
            { Catalog.Rooms => x.RoomId, Catalog.Trainers => x.TrainerId, _ => x.LessonTypeId });
        if (kind == Catalog.LessonTypes)
            used |= repository.GetMembers().Any(m => repository.GetEnrollments(m.Id).Any(e => e.LessonTypeId == id));
        if (used) throw new ConflictException("Bu kayıt bir oturumda veya ders kaydında kullanılıyor. Önce onları değiştirin.");
        repository.DeleteItem(kind, id);
    }

    private void Ensure(Catalog kind, int id)
    {
        var list = kind switch { Catalog.Rooms => GetRooms(), Catalog.Trainers => GetTrainers(), _ => GetLessonTypes() };
        
        if (!list.Any(x => x.Id == id)) throw new KeyNotFoundException("Kayıt bulunamadı.");
    }

    public IReadOnlyList<LookupDto> GetRooms()
    {
        return repository.GetRooms()
            .Select(x => new LookupDto(x.Id, x.Name))
            .ToArray();
    }

   public IReadOnlyList<LookupDto> GetTrainers()
    {
        return repository.GetTrainers()
            .Select(x => new LookupDto(x.Id, x.Name))
            .ToArray();
    }

    public IReadOnlyList<TrainerDto> GetTrainerList() =>
        repository.GetTrainers().Select(x => new TrainerDto(x.Id, x.Name, x.HourlyFee)).ToArray();

    public IReadOnlyList<LookupDto> GetLessonTypes()
    {
        return repository.GetLessonTypes()
            .Select(x => new LookupDto(x.Id, x.Name))
            .ToArray();
    }

    public TrainerFeeDto GetTrainerFee(int id)
    {
        var trainer = repository.GetTrainer(id) ?? throw new KeyNotFoundException("Eğitmen bulunamadı.");
        return new TrainerFeeDto(trainer.Id, trainer.HourlyFee, "TRY");
    }

    public TrainerFeeDto UpdateTrainerFee(int id, TrainerFeeRequest request)
    {
        var trainer = repository.GetTrainer(id) ?? throw new KeyNotFoundException("Eğitmen bulunamadı.");
        var amount = InputRules.Money(request.HourlyFee, "Saatlik ücret");
        repository.UpdateTrainer(trainer with { HourlyFee = amount });
        return GetTrainerFee(id);
    }
}
