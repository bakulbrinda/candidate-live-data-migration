/****** Object:  StoredProcedure [dbo].[IMMVC_AuthenticateUserPasswordless]    Script Date: 10/18/2024 12:33:02 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


            
-- =============================================            
-- Author:  Rushikesh Joshi            
-- Create date: 28th March 2022            
-- Description: For an user authenticated with sso and given Email, return user related information (app MVC)            
-- =============================================            
CREATE     PROCEDURE [dbo].[IMMVC_AuthenticateUserPasswordless]            
 @Email nvarchar(256),                      
 @HasTests int = 0 OUT,             
 @TotalTests BigInt =null OUT             
AS            
BEGIN TRY            
            
 declare @OfferId BIGINT,            
   @OfferValidity DATETIME,            
   @CustomerId BIGINT =(SELECT um.CustomerId FROM dbo.UserMaster um WHERE um.Email = @Email AND um.Status = 1),            
   @AllowedUsers int,            
   @PremiumTest int,            
   @PremiumSkill int,            
   @VideoProctoring int, ---Added by vijay for video proctoring on 10/9/2019             
   @Interviews int, -- ---Added by Namita for Mocha Live on 20/07/2020            
   @ImageProctoring int, ---Added by namita for image proctoring on 12/10/2020         
   @MultipleLinkInvite int, ---Added by namita for multiple link invite on 23/10/2020         
   @CodeQuality int ---Added by namita for Code Quality on 17/03/2021       
     
            
 SELECT             
  @OfferId = 0,             
  @OfferValidity = getdate(),             
  @AllowedUsers= isnull(IML.AllowedUsers,1),            
  @PremiumTest=IsNULL(IML.PremiumTest,0),            
  @PremiumSkill= ISNULL(IML.PremiumSkill,0),            
  @VideoProctoring=ISNULL(IML.VideoProctoring,0), ---Added by vijay for video proctoring on 10/9/2019             
  @Interviews=ISNULL(IML.MochaLive,0), ---Added by Namita for Mocha Live on 20/07/2020            
  @ImageProctoring=ISNULL(IML.ImageProctoring,1), ---Added by namita for image proctoring on 12/10/2020        
  @MultipleLinkInvite=ISNULL(IML.MultipleLinkInvite,0), ---Added by namita for multiple link invite on 23/10/2020        
  @CodeQuality=ISNULL(IML.CodeQuality,0) ---Added by namita for Code Quality on 17/03/2021        
 FROM             
 ImPayment_CustomerSubscriptions CS             
 LEFT join Impayment_Locks IML on CS.CustomerId=IML.CustomerId             
 WHERE             
 CS.CustomerId = @CustomerId            
                    
   Set @TotalTests=(Select top 1 AllowTests from ImPayment_SubscriptionTransactions where CustomerId=@CustomerId AND dbo.ImPayment_SubscriptionTransactions.AllowTests > 0  order by SubscriptionTransactionId desc)            
            
 SELECT TOP 1            
    ISNULL([UserId],0) UserId ,             
    ISNULL([CustomerId],0) CustomerId,             
    ISNULL([FirstName],'') UserName,             
   Case When ISNULL([RoleId],0)=1 Then 3            --Modified by gaurav            
   Else RoleId End AS [RoleId],           
   Case When ISNULL([RoleId],0)=1 Then 1            --Modified by gaurav            
   Else 0 End AS [Support_RoleId],            
    ISNULL([Email], '') LoginEmail,             
    ISNULL([CompanyType],0) CompanyType,             
    ISNULL([CompanyName],'') CompanyName,             
    ISNULL([CompanyEmail],'') CompanyEmail,              
    ISNULL([Password],'') [Password],             
    ISNULL([LogoUrl],'')CompanyLogo,                 
    CASE WHEN [Status]=1 AND [CustomerStatus]=1 AND [Verified] = 1 THEN  [Status] WHEN ISNULL([Verified],0) = 0 AND [Status]=1 THEN 2 ELSE 3 END AS  [Status], --- Modified by vijay-------                 
    [VerificationGuid],             
    [Phone],            
    [VerifiedOn],            
    CASE  WHEN ISNULL([PlanId], 1) = 1 or ISNULL([PlanId], 13) = 13  THEN  0                      
    ELSE 1  END AS  SignupStatus,            
    ISNULL([Verified],0) VerifiedStatus,            
    ISNULL(@OfferId, 0) OfferId,             
    @OfferValidity OfferValidity,            
    ISNULL(@AllowedUsers, 1) AllowedUsers,            
    ISNULL(@PremiumTest, 0) PremiumTest,            
    ISNULL(@PremiumSkill, 0) PremiumSkill,            
    @VideoProctoring VideoProctoring, ---Added by vijay for video proctoring on 10/9/2019             
    ISNULL(@Interviews,0) Interviews, ---Added by Namita for Mocha Live on 20/07/2020            
    isnull(dbo.v_UserMaster.TimeZoneName,'UTC') TimeZoneName,            
    isnull(dbo.v_UserMaster.TimeZoneId,0) TimeZoneId, -- added by namita for upskilling            
    isnull([CustomURL],'') CustomTestURL,            
    isnull([CommunicationEmailId], [Email]) CommunicationEmailId,    -- added by namita            
    isnull([AccountTypeId],'') AccountTypeId,     -- Added by Viveka  for Upskilling        
 isnull(SupportEmailId,'') SupportEmailId,     -- Added by Viveka for WhiteLabeling on 23/07/2020        
 isnull(CompanyFavicon,'') CompanyFavicon,     -- Added by Viveka for WhiteLabeling on 23/07/2020        
 @ImageProctoring ImageProctoring, ---Added by namita for image proctoring on 12/10/2020             
 @MultipleLinkInvite MultipleLinkInvite,---Added by namita for multiple link invite on 23/10/2020             
 ISNULL(@CodeQuality,0) CodeQuality---Added by namita for Code Quality on 17/03/2021       
      
           
   FROM             
       [v_UserMaster]            
    WHERE             
      Email = @Email             
    ORDER BY [Status] ASC            
            
            
    IF EXISTS ( SELECT 1 FROM dbo.CustTest ct WHERE ct.UserID IN (SELECT um.UserID FROM dbo.UserMaster um WHERE um.Email = @Email AND um.Status = 1) AND ct.[Status] = 1 )            
    BEGIN            
    SET @HasTests = 1            
    END            
    ELSE            
    BEGIN            
    SET @HasTests = 0            
    END            
END TRY            
BEGIN CATCH            
 INSERT INTO dbo.ErrorLog (SPName,ErrorDesc,TmeStamp, OtherInfo)            
 SELECT ERROR_PROCEDURE(),ERROR_MESSAGE(),(SELECT DATEadd(minute,330,GetUTCdate())), 'Email='+@Email            
END CATCH            
            
            
            
            
            
            
GO
