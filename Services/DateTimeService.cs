using ProductStoreApi.Interfaces;

namespace ProductStoreApi.Services;

public class DateTimeService : IDateTimeService
{
    public DateTime GetCurrentDateTime()
    {
        return DateTime.Now;
    }
}