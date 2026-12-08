using RoommateApp.Web.Client;

namespace RoommateApp.Web.Client.Services
{
    public class ApartmentStateService
    {
        private readonly ApartmentClient _apartmentClient;

        public int Id { get; private set; }
        public string ApartmentName { get; set; } = "No room selected";
        public string Name => ApartmentName;
        public int RewardThreshold { get; set; } = 5000;
        public string RewardDescription { get; set; } = "Friday Pizza Night! 🍕";
        public List<string> CustomColumns { get; set; } = new();
        public string ResetSchedule { get; set; } = "Sunday 12:00 AM";
        public string InviteCode { get; private set; } = string.Empty;

        public event Action? OnChange;

        public ApartmentStateService(ApartmentClient apartmentClient)
        {
            _apartmentClient = apartmentClient;
        }

        public async Task LoadAsync(int? targetApartmentId = null)
        {
            int idToLoad = targetApartmentId ?? (Id > 0 ? Id : 1);

            try
            {
                var apt = await _apartmentClient.GetApartmentAsync(idToLoad);
                if (apt != null)
                {
                    Id = apt.Id;
                    ApartmentName = apt.Name;
                    RewardThreshold = apt.RewardThreshold;
                    RewardDescription = string.IsNullOrWhiteSpace(apt.RewardDescription)
                        ? "Friday Pizza Night! 🍕"
                        : apt.RewardDescription;
                    CustomColumns = apt.CustomColumns?.ToList() ?? new List<string>();
                    ResetSchedule = string.IsNullOrWhiteSpace(apt.ResetSchedule)
                        ? "Sunday 12:00 AM"
                        : apt.ResetSchedule;
                    InviteCode = apt.InviteCode ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading apartment state: {ex.Message}");
            }
            finally
            {
                NotifyStateChanged();
            }
        }

        public async Task SaveAsync(string name, int threshold, string rewardDesc, string schedule)
        {
            try
            {
                ApartmentName = name;
                RewardThreshold = threshold;
                RewardDescription = rewardDesc;
                ResetSchedule = schedule;

                var updated = await _apartmentClient.UpdateApartmentAsync(new ApartmentDto
                {
                    Id = Id,
                    Name = name,
                    RewardThreshold = threshold,
                    RewardDescription = rewardDesc,
                    CustomColumns = CustomColumns,
                    ResetSchedule = schedule,
                    InviteCode = InviteCode
                });

                if (updated != null)
                {
                    ApartmentName = updated.Name;
                    RewardThreshold = updated.RewardThreshold;
                    RewardDescription = updated.RewardDescription;
                    CustomColumns = updated.CustomColumns?.ToList() ?? new List<string>();
                    ResetSchedule = updated.ResetSchedule;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving apartment state: {ex.Message}");
            }
            finally
            {
                NotifyStateChanged();
            }
        }

        public async Task SaveCustomColumnsAsync(List<string> customColumns)
        {
            if (Id <= 0) return;

            try
            {
                CustomColumns = customColumns.ToList();
                await _apartmentClient.UpdateColumnsAsync(Id, CustomColumns);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving custom columns: {ex.Message}");
            }
            finally
            {
                NotifyStateChanged();
            }
        }

        public async Task DeleteApartmentAsync()
        {
            if (Id <= 0) return;

            int currentId = Id;
            try
            {
                await _apartmentClient.DeleteApartmentAsync(currentId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting apartment from server: {ex.Message}");
                throw;
            }
        }

        public void Reset()
        {
            Id = 0;
            ApartmentName = "No room selected";
            RewardThreshold = 5000;
            RewardDescription = "Friday Pizza Night! 🍕";
            CustomColumns = new List<string>();
            ResetSchedule = "Sunday 12:00 AM";
            InviteCode = string.Empty;
            NotifyStateChanged();
        }

        public void NotifyStateChanged() => OnChange?.Invoke();
    }
}