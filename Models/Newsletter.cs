using MAS_32_Laskowski_Micha³_s27642;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

public class Newsletter
{
    [Key]
    public int Id { get; set; }
    public string Text { get; set; }
    public List<NewsletterHistory> NewsletterHistory { get; set; } = new();

    public Newsletter(string text)
    {
        this.Text = text;
    }
    public List<NewsletterHistory> GetNewsletterHistory()
    {
        return NewsletterHistory;
    }
    public void AddNewsletterHistory(NewsletterHistory newsletterHistory)
    {
        NewsletterHistory.Add(newsletterHistory);
    }
    public void RemoveNewsletterHistory(NewsletterHistory newsletterHistory)
    {
        NewsletterHistory.Remove(newsletterHistory);
    }
    public void UpdateNewsletter() { }
    public void SendNewsletter() { }
}