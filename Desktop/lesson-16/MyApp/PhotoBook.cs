using System;

namespace MyApp;

public class PhotoBook
{
    int numPages { get; set; }
    public PhotoBook(){numPages = 16;}
    public PhotoBook(int numPages)
    {
        this.numPages = numPages;
    }
    public int GetNumberPages()
    {
        return numPages;
    }

}
