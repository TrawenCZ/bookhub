using BusinessLayer.DTOs.PublisherDTOs;
using BusinessLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Helpers;

namespace WebMVC.Areas.Admin.Controllers;

public class PublisherController : AdminAbstractController
{
    private readonly IPublisherService _publisherService;

    public PublisherController(IPublisherService publisherService)
    {
        _publisherService = publisherService;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var publisher = await _publisherService.GetPublisherByIdAsync(id);
        if (publisher == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("Publisher"));
        }
        return View(publisher);
    }

    [HttpPost]
    public async Task<IActionResult> Create(AddPublisherDto publisherDto)
    {
        var newPublisher = await _publisherService.AddPublisherAsync(publisherDto);
        return View("Detail", newPublisher);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var publisherToEdit = await _publisherService.GetPublisherByIdAsAsync<UpdatePublisherDto>(
            id
        );
        if (publisherToEdit == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("Publisher"));
        }

        return View(publisherToEdit);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UpdatePublisherDto updatePublisherDto)
    {
        if (ModelState.IsValid)
        {
            var updatedPublisher = await _publisherService.UpdatePublisherAsync(updatePublisherDto);
            return View("Detail", updatedPublisher);
        }

        return View("_ErrorMessage", ModelState.ConvertErrorsToViewModel());
    }
}
