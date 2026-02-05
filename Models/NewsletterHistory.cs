using MAS_32_Laskowski_Micha³_s27642;
using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;

public class NewsletterHistory
{
    [Key]
    public int Id { get; set; }
    public DateTime SentDate { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public int NewsletterId { get; set; }
    public Newsletter Newsletter { get; set; }


    public NewsletterHistory()
    {

    }
    public NewsletterHistory(User client, Newsletter newsletter)
    {
        SentDate = DateTime.Now;
    }
    public User GetClient()
    {
        return User;
    }
    public void SetClient(User client)
    {
        if(User != null) 
        {
            User.RemoveNewsletterHistory(this);
        }
        User = client;
        User.AddNewsletterHistory(this);
    }
    public Newsletter GetNewsletter()
    {
        return Newsletter;
    }
    public void SetNewsletter(Newsletter newsletter)
    {
        if(Newsletter != null)
        {
            Newsletter.RemoveNewsletterHistory(this);
        }
        Newsletter = newsletter;
        Newsletter.AddNewsletterHistory(this);
    }
}
