using Supabase;
public class ImageService
{
    private readonly Client _supabase;

    public ImageService(Client supabase)
    {
        _supabase = supabase;
    }

    
}