namespace RentalRates
{
    public struct Trip
    {
        public int Minutes;
        public int Km;

        public Trip(int minutes, int km)
        {
            Minutes = minutes;
            Km = km;
        }
    }
}
