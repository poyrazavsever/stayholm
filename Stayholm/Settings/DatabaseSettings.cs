namespace Stayholm.Settings
{
    public class DatabaseSettings
    {
        public string ConnectionString { get; set; }

        public string DatabaseName { get; set; }

        public int CategoryCollectionName { get; set; }
        public int HouseCollectionName { get; set; }
        public int ReviewCollectionName { get; set; }
        public int ReservationCollectionName { get; set; }
    }
}
