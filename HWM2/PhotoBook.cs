namespace HWM2
{
    public class PhotoBook
    {
        private int numpages;
        public PhotoBook()
        {
            numpages = 16;
        }
        public PhotoBook(int a)
        {
            numpages = a;
        }
        public int GetNumPages()
        {
            return numpages;
        }
    }
}