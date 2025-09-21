using AutoMapper;
using BusinessLayer.DTOs.GiftCardDTOs;
using BusinessLayer.Services.Interfaces;
using BusinessLayer.Utils;
using DataAccessLayer.Entities;
using Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services;

public class GiftCardService : AbstractService, IGiftCardService
{
    public GiftCardService(IUnitOfWork unitOfWork, IMapper mapper)
        : base(unitOfWork, mapper) { }

    // GIFT CARD METHODS
    public async Task<ResponseGiftCardDto> AddGiftCardAsync(AddGiftCardDto addGiftCardDto)
    {
        var newGiftCard = _mapper.Map<GiftCard>(addGiftCardDto);
        newGiftCard.Codes = GenerateCodes(newGiftCard.Id, addGiftCardDto.CountOfCodes);
        _unitOfWork.GiftCardRepository.Add(newGiftCard);

        await _unitOfWork.CommitAsync();
        return _mapper.Map<ResponseGiftCardDto>(newGiftCard);
    }

    public async Task<ResponseGiftCardDto?> UpdateGiftCardAsync(UpdateGiftCardDto updateGiftCardDto)
    {
        var GiftCardToUpdate = await _unitOfWork.GiftCardRepository.GetByIdAsync(
            updateGiftCardDto.Id
        );

        if (GiftCardToUpdate == null)
        {
            return null;
        }

        GiftCardToUpdate = _mapper.Map(updateGiftCardDto, GiftCardToUpdate);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseGiftCardDto>(GiftCardToUpdate);
    }

    public async Task<ResponseGiftCardDto?> GetGiftCardByIdAsync(int id)
    {
        var GiftCard = await _unitOfWork.GiftCardRepository.GetByIdAsync(id);

        return GiftCard == null ? null : _mapper.Map<ResponseGiftCardDto>(GiftCard);
    }

    public async Task<T?> GetGiftCardByIdAsAsync<T>(int id)
    {
        var giftCard = await _unitOfWork.GiftCardRepository.GetByIdAsync(id);
        return giftCard is null ? default : _mapper.Map<T>(giftCard);
    }

    public async Task<ResponseGiftCardDto?> DeleteGiftCardByIdAsync(int id)
    {
        var GiftCardToDelete = await _unitOfWork.GiftCardRepository.GetByIdAsync(id);

        if (GiftCardToDelete == null)
        {
            return null;
        }

        foreach (var code in GiftCardToDelete.Codes)
        {
            _unitOfWork.GiftCardCodeRepository.MarkAsDeleted(code);
        }

        _unitOfWork.GiftCardRepository.MarkAsDeleted(GiftCardToDelete);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseGiftCardDto>(GiftCardToDelete);
    }

    // GIFT CARD CODE METHODS
    public async Task<ResponseGiftCardCodeDto?> GetGiftCardCodeByCode(string code)
    {
        var GiftCardCode = await _unitOfWork
            .GiftCardCodeRepository.GetQueryableAsNoTracking()
            .Where(c => c.Code == code)
            .FirstOrDefaultAsync();

        return GiftCardCode == null ? null : _mapper.Map<ResponseGiftCardCodeDto>(GiftCardCode);
    }

    public async Task<bool> ApplyGiftCardCodeAsync(string giftCardCode, int userId)
    {
        var giftCardCodeToUpdate = await _unitOfWork
            .GiftCardCodeRepository.GetQueryable()
            .Where(gcc => gcc.Code == giftCardCode)
            .FirstOrDefaultAsync();

        if (giftCardCodeToUpdate == null || !IsValid(giftCardCodeToUpdate))
        {
            return false;
        }

        var userToAssign = await _unitOfWork.UserRepository.GetByIdAsync(userId);

        if (userToAssign == null)
        {
            return false;
        }

        giftCardCodeToUpdate.AppliedBy ??= new();
        giftCardCodeToUpdate.AppliedBy.Add(userToAssign);

        await _unitOfWork.CommitAsync();

        return true;
    }

    public async Task<bool> WithdrawGiftCardCodeAsync(int giftCardCodeId, int userId)
    {
        var giftCardCodeToUpdate = await _unitOfWork.GiftCardCodeRepository.GetByIdAsync(
            giftCardCodeId
        );

        if (giftCardCodeToUpdate == null || !IsValid(giftCardCodeToUpdate))
        {
            return false;
        }

        var userToWithdraw = await _unitOfWork.UserRepository.GetByIdAsync(userId);

        if (userToWithdraw == null)
        {
            return false;
        }

        giftCardCodeToUpdate.AppliedBy?.Remove(userToWithdraw);

        await _unitOfWork.CommitAsync();

        return true;
    }

    public async Task<List<ResponseGiftCardCodeDto>> GetAppliedGiftCardCodesByUserIdAsync(
        int userId
    )
    {
        var appliedGiftCardCodes = await _unitOfWork
            .GiftCardCodeRepository.GetQueryableAsNoTracking()
            .MemberContainsId(userId, gcc => gcc.AppliedBy)
            .ToListAsync();
        return appliedGiftCardCodes.Select(_mapper.Map<ResponseGiftCardCodeDto>).ToList();
    }

    private List<GiftCardCode> GenerateCodes(int giftCardId, int count)
    {
        var result = new List<GiftCardCode>();
        for (int i = 0; i < count; i++)
        {
            var newCode = GiftCardCodeGenerator.GenerateCode();
            while (
                _unitOfWork
                    .GiftCardCodeRepository.GetQueryableAsNoTracking()
                    .Any(code => code.Code == newCode)
            )
            {
                newCode = GiftCardCodeGenerator.GenerateCode();
            }
            var newGiftCardCode = new GiftCardCode { Code = newCode, GiftCardId = giftCardId };
            result.Add(newGiftCardCode);
            _unitOfWork.GiftCardCodeRepository.Add(newGiftCardCode);
        }
        return result;
    }

    private bool IsValid(GiftCardCode code)
    {
        return !code.IsRedeemed
            && (code.GiftCard.ValidFrom == null || code.GiftCard.ValidFrom <= DateTime.Now)
            && (code.GiftCard.ValidUntil == null || code.GiftCard.ValidUntil >= DateTime.Now);
    }
}
