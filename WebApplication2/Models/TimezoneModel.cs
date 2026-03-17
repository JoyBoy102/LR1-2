namespace WebApplication2.Models
{
    public class TimezoneModel
    {
        public string SelectedTimezone { get; set; }

        // Для отображения в представлении
        public string GetTimezoneInfo()
        {
            return SelectedTimezone switch
            {
                "Москва" => "Москва (UTC+3) - текущее время: " + DateTime.UtcNow.AddHours(3).ToString("HH:mm:ss"),
                "Уфа" => "Уфа (UTC+5) - текущее время: " + DateTime.UtcNow.AddHours(5).ToString("HH:mm:ss"),
                "Владивосток" => "Владивосток (UTC+10) - текущее время: " + DateTime.UtcNow.AddHours(10).ToString("HH:mm:ss"),
                _ => "Часовой пояс не выбран"
            };
        }
    }
}
