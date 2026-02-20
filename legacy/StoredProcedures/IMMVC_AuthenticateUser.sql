/****** Object:  StoredProcedure [dbo].[IMMVC_AuthenticateUser]    Script Date: 10/18/2024 12:33:02 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

                    
-- =============================================                    
-- Author:  Preeya Ghorpade                    
-- Create date: 16th July 2014                    
-- Description: Authenticate user for given Email and Pwd, return user related information (app MVC)                    
-- =============================================                    
CREATE OR ALTER PROCEDURE [dbo].[IMMVC_AuthenticateUser]                    
 @Email nvarchar(256),                    
 @Password nvarchar(256) = NULL,                    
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
   @CodeQuality int, ---Added by namita for Code Quality on 17/03/2021        
         
   @ProjectBaseAssessment int, --Added by viveka on 12/02/22 for PBA      
   @UniqueTestLink int,  --Added by Viveka on 25 Jan 2023 for Mena HR Unique Link    
   @AISkillMatch int     ---Added by namita for AI Skills Match Flag on 27/02/2024       
                    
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
  @CodeQuality=ISNULL(IML.CodeQuality,0), ---Added by namita for Code Quality on 17/03/2021        
        
  @ProjectBaseAssessment = ISNULL(IML.ProjectBaseAssessment,0),  --Added by viveka on 12/02/22 for PBA      
    
  @UniqueTestLink = ISNULL(IML.UniqueTestLink,0),  --Added by Viveka on 25 Jan 2023 for Mena HR Unique Link   
  @AISkillMatch = ISNULL(IML.AISkillMatch,0)	---Added by namita for AI Skill Match Flag on 27/02/2024
 FROM                     
 ImPayment_CustomerSubscriptions CS                     
 LEFT join Impayment_Locks IML on CS.CustomerId=IML.CustomerId                     
 WHERE                     
 CS.CustomerId = @CustomerId                    
                    
 ----last logged Inn            commented by ragini for password policy updates on 07/02/2022        
 --update UserMaster set LastSignedIn=getutcdate() where Email = @Email AND [Status]=1 and                    
 --  ([Verified] = 0 or[Password]= CASE ISNULL(@Password,'') WHEN '' THEN  [Password] ELSE  @Password END )  --Added by gaurav to store Last Logged in data                    
                    
     --Total No. Of Tests //TO DO                    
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
 ISNULL(@CodeQuality,0) CodeQuality,---Added by namita for Code Quality on 17/03/2021          
       
 ISNULL(@ProjectBaseAssessment,0) ProjectBaseAssessment,  --Added by viveka on 12/02/22 for PBA      
              
 @UniqueTestLink UniqueTestLink, --Added by Viveka on 25 Jan 2023 for Mena HR Unique Link          
	  ISNULL(@AISkillMatch,0) AISkillMatch  ---Added by namita for AI Skill Match Flag on 27/02/2024   
   FROM                     
       [v_UserMaster]                    
    WHERE                     
      Email = @Email                     
  AND                     
    ([Verified] = 0 or[Password]= CASE ISNULL(@Password,'') WHEN '' THEN  [Password] ELSE  @Password END )                     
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
 SELECT ERROR_PROCEDURE(),ERROR_MESSAGE(),(SELECT DATEadd(minute,330,GetUTCdate())), 'Email='+@Email+' | '+'PWD='+@Password                    
END CATCH                    
                    
                    
GO
