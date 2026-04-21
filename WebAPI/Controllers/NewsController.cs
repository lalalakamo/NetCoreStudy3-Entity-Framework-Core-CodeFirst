using Microsoft.AspNetCore.Mvc;
using System;
using WebAPI.Dtos;
using WebAPI.Models;
using WebAPI.Parameters;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsController : ControllerBase
    {
        private readonly WebContext _webContext;
        
        public NewsController(WebContext webContext)
        {
            _webContext = webContext;
        }


        // GET: api/<NewsController>
        //[HttpGet]
        //public IEnumerable<NewsDto> Get()
        //{
        //    var result = _webContext.News
        //        .Select(a => new NewsDto
        //        { 
        //            NewsId = a.NewsId, 
        //            Title = a.Title,
        //            Content = a.Content,
        //            StartDateTime = a.StartDateTime,
        //            EndDateTime =a.EndDateTime,
        //            Click =a.Click
        //        }).ToList();



        //    return result;
        //}

        //GET api/<NewsController>/5
        [HttpGet]
        public IEnumerable<NewsDto> Get([FromQuery]NewsSelectParameter value)
        {
            var result = _webContext.News
                .Select(a => new NewsDto
                {
                    Title = a.Title,
                    Content = a.Content,
                    NewsId= a.NewsId,
                    StartDateTime = a.StartDateTime,
                    EndDateTime = a.EndDateTime,
                    Click = a.Click
                });
            if (!string.IsNullOrWhiteSpace(value.Title))
            {
                result = result.Where(a => a.Title == value.Title);
            }
            if (!string.IsNullOrWhiteSpace(value.Content))
            {
                result = result.Where(a => a.Content.Contains(value.Content));
            }
            if (value.StartDateTime != null)
            {
                result = result.Where(a => a.StartDateTime.Date == ((DateTime)value.StartDateTime).Date);
            }
            if (value.minclick != null && value.maxclick != null)
            {
                result = result.Where(a => a.Click >= value.minclick && a.Click <= value.maxclick);
            }

            return result;
        }

        [HttpGet("From/{value}")]
        public dynamic GetFrom([FromRoute] string value,
            [FromQuery] string value2,
            [FromBody] string value3)
        {
            List<dynamic> result = new List<dynamic>();

            result.Add(value);
            result.Add(value2);
            result.Add(value3);

            return result;

        }

        // POST api/<NewsController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<NewsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<NewsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
