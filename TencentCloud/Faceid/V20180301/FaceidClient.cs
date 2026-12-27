/*
 * Copyright (c) 2018 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Faceid.V20180301
{

   using System.Threading.Tasks;
   using TencentCloud.Faceid.V20180301.Models;

   public class FaceidClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "faceid.intl.tencentcloudapi.com";
       private const string version = "2018-03-01";
       private const string sdkVersion = "SDK_NET_3.0.1453";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public FaceidClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.EN_US })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public FaceidClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// This API is used to apply for a token before calling the liveness detection service each time. This token is required for initiating the verification process and getting the result after the verification is completed.
        /// </summary>
        /// <param name="req"><see cref="ApplyLivenessTokenRequest"/></param>
        /// <returns><see cref="ApplyLivenessTokenResponse"/></returns>
        public Task<ApplyLivenessTokenResponse> ApplyLivenessToken(ApplyLivenessTokenRequest req)
        {
            return InternalRequestAsync<ApplyLivenessTokenResponse>(req, "ApplyLivenessToken");
        }

        /// <summary>
        /// This API is used to apply for a token before calling the liveness detection service each time. This token is required for initiating the verification process and getting the result after the verification is completed.
        /// </summary>
        /// <param name="req"><see cref="ApplyLivenessTokenRequest"/></param>
        /// <returns><see cref="ApplyLivenessTokenResponse"/></returns>
        public ApplyLivenessTokenResponse ApplyLivenessTokenSync(ApplyLivenessTokenRequest req)
        {
            return InternalRequestAsync<ApplyLivenessTokenResponse>(req, "ApplyLivenessToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to apply for a token before calling the eKYC SDK service each time. This token is required for initiating the verification process and getting the result after the verification is completed.
        /// </summary>
        /// <param name="req"><see cref="ApplySdkVerificationTokenRequest"/></param>
        /// <returns><see cref="ApplySdkVerificationTokenResponse"/></returns>
        public Task<ApplySdkVerificationTokenResponse> ApplySdkVerificationToken(ApplySdkVerificationTokenRequest req)
        {
            return InternalRequestAsync<ApplySdkVerificationTokenResponse>(req, "ApplySdkVerificationToken");
        }

        /// <summary>
        /// This API is used to apply for a token before calling the eKYC SDK service each time. This token is required for initiating the verification process and getting the result after the verification is completed.
        /// </summary>
        /// <param name="req"><see cref="ApplySdkVerificationTokenRequest"/></param>
        /// <returns><see cref="ApplySdkVerificationTokenResponse"/></returns>
        public ApplySdkVerificationTokenResponse ApplySdkVerificationTokenSync(ApplySdkVerificationTokenRequest req)
        {
            return InternalRequestAsync<ApplySdkVerificationTokenResponse>(req, "ApplySdkVerificationToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Before each call to the Web verification service, you need to call this API to obtain a BizToken and save it for initiating the verification process. After the verification is completed, the BizToken is used to obtain the result information. The BizToken is valid for 10 minutes.
        /// </summary>
        /// <param name="req"><see cref="ApplyWebVerificationBizTokenIntlRequest"/></param>
        /// <returns><see cref="ApplyWebVerificationBizTokenIntlResponse"/></returns>
        public Task<ApplyWebVerificationBizTokenIntlResponse> ApplyWebVerificationBizTokenIntl(ApplyWebVerificationBizTokenIntlRequest req)
        {
            return InternalRequestAsync<ApplyWebVerificationBizTokenIntlResponse>(req, "ApplyWebVerificationBizTokenIntl");
        }

        /// <summary>
        /// Before each call to the Web verification service, you need to call this API to obtain a BizToken and save it for initiating the verification process. After the verification is completed, the BizToken is used to obtain the result information. The BizToken is valid for 10 minutes.
        /// </summary>
        /// <param name="req"><see cref="ApplyWebVerificationBizTokenIntlRequest"/></param>
        /// <returns><see cref="ApplyWebVerificationBizTokenIntlResponse"/></returns>
        public ApplyWebVerificationBizTokenIntlResponse ApplyWebVerificationBizTokenIntlSync(ApplyWebVerificationBizTokenIntlRequest req)
        {
            return InternalRequestAsync<ApplyWebVerificationBizTokenIntlResponse>(req, "ApplyWebVerificationBizTokenIntl")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to validate the authenticity and consistency of the name and bank card number.
        /// </summary>
        /// <param name="req"><see cref="BankCard2EVerificationRequest"/></param>
        /// <returns><see cref="BankCard2EVerificationResponse"/></returns>
        public Task<BankCard2EVerificationResponse> BankCard2EVerification(BankCard2EVerificationRequest req)
        {
            return InternalRequestAsync<BankCard2EVerificationResponse>(req, "BankCard2EVerification");
        }

        /// <summary>
        /// This API is used to validate the authenticity and consistency of the name and bank card number.
        /// </summary>
        /// <param name="req"><see cref="BankCard2EVerificationRequest"/></param>
        /// <returns><see cref="BankCard2EVerificationResponse"/></returns>
        public BankCard2EVerificationResponse BankCard2EVerificationSync(BankCard2EVerificationRequest req)
        {
            return InternalRequestAsync<BankCard2EVerificationResponse>(req, "BankCard2EVerification")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to verify the authenticity and consistency of the bank card number, name, ID number, and mobile number for account opening.
        /// </summary>
        /// <param name="req"><see cref="BankCard4EVerificationRequest"/></param>
        /// <returns><see cref="BankCard4EVerificationResponse"/></returns>
        public Task<BankCard4EVerificationResponse> BankCard4EVerification(BankCard4EVerificationRequest req)
        {
            return InternalRequestAsync<BankCard4EVerificationResponse>(req, "BankCard4EVerification");
        }

        /// <summary>
        /// This API is used to verify the authenticity and consistency of the bank card number, name, ID number, and mobile number for account opening.
        /// </summary>
        /// <param name="req"><see cref="BankCard4EVerificationRequest"/></param>
        /// <returns><see cref="BankCard4EVerificationResponse"/></returns>
        public BankCard4EVerificationResponse BankCard4EVerificationSync(BankCard4EVerificationRequest req)
        {
            return InternalRequestAsync<BankCard4EVerificationResponse>(req, "BankCard4EVerification")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to verify the authenticity and consistency of the bank card number, name, and ID number of information.
        /// </summary>
        /// <param name="req"><see cref="BankCardVerificationRequest"/></param>
        /// <returns><see cref="BankCardVerificationResponse"/></returns>
        public Task<BankCardVerificationResponse> BankCardVerification(BankCardVerificationRequest req)
        {
            return InternalRequestAsync<BankCardVerificationResponse>(req, "BankCardVerification");
        }

        /// <summary>
        /// This API is used to verify the authenticity and consistency of the bank card number, name, and ID number of information.
        /// </summary>
        /// <param name="req"><see cref="BankCardVerificationRequest"/></param>
        /// <returns><see cref="BankCardVerificationResponse"/></returns>
        public BankCardVerificationResponse BankCardVerificationSync(BankCardVerificationRequest req)
        {
            return InternalRequestAsync<BankCardVerificationResponse>(req, "BankCardVerification")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Bank card basic information query
        /// </summary>
        /// <param name="req"><see cref="CheckBankCardInformationRequest"/></param>
        /// <returns><see cref="CheckBankCardInformationResponse"/></returns>
        public Task<CheckBankCardInformationResponse> CheckBankCardInformation(CheckBankCardInformationRequest req)
        {
            return InternalRequestAsync<CheckBankCardInformationResponse>(req, "CheckBankCardInformation");
        }

        /// <summary>
        /// Bank card basic information query
        /// </summary>
        /// <param name="req"><see cref="CheckBankCardInformationRequest"/></param>
        /// <returns><see cref="CheckBankCardInformationResponse"/></returns>
        public CheckBankCardInformationResponse CheckBankCardInformationSync(CheckBankCardInformationRequest req)
        {
            return InternalRequestAsync<CheckBankCardInformationResponse>(req, "CheckBankCardInformation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to import the ID card portrait side photo, recognize the information on the ID card photo, and compare the name, identity card number, and ID card portrait photo with the ID photo in the authoritative database to verify if they belong to the same person, thereby verifying the authenticity of the identity card information.
        /// </summary>
        /// <param name="req"><see cref="CheckIdCardInformationRequest"/></param>
        /// <returns><see cref="CheckIdCardInformationResponse"/></returns>
        public Task<CheckIdCardInformationResponse> CheckIdCardInformation(CheckIdCardInformationRequest req)
        {
            return InternalRequestAsync<CheckIdCardInformationResponse>(req, "CheckIdCardInformation");
        }

        /// <summary>
        /// This API is used to import the ID card portrait side photo, recognize the information on the ID card photo, and compare the name, identity card number, and ID card portrait photo with the ID photo in the authoritative database to verify if they belong to the same person, thereby verifying the authenticity of the identity card information.
        /// </summary>
        /// <param name="req"><see cref="CheckIdCardInformationRequest"/></param>
        /// <returns><see cref="CheckIdCardInformationResponse"/></returns>
        public CheckIdCardInformationResponse CheckIdCardInformationSync(CheckIdCardInformationRequest req)
        {
            return InternalRequestAsync<CheckIdCardInformationResponse>(req, "CheckIdCardInformation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to validate the authenticity and consistency of the name, identity card number, and valid period.
        /// </summary>
        /// <param name="req"><see cref="CheckIdNameDateRequest"/></param>
        /// <returns><see cref="CheckIdNameDateResponse"/></returns>
        public Task<CheckIdNameDateResponse> CheckIdNameDate(CheckIdNameDateRequest req)
        {
            return InternalRequestAsync<CheckIdNameDateResponse>(req, "CheckIdNameDate");
        }

        /// <summary>
        /// This API is used to validate the authenticity and consistency of the name, identity card number, and valid period.
        /// </summary>
        /// <param name="req"><see cref="CheckIdNameDateRequest"/></param>
        /// <returns><see cref="CheckIdNameDateResponse"/></returns>
        public CheckIdNameDateResponse CheckIdNameDateSync(CheckIdNameDateRequest req)
        {
            return InternalRequestAsync<CheckIdNameDateResponse>(req, "CheckIdNameDate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to determine whether a video contains a real person and compare the person in the video with a photo for online identity verification. By passing a video and a photo to the API, it first determines whether the video contains a real person. If so, it then determines whether the person in the video and the person in the uploaded photo are the same person, and returns the verification result.
        /// </summary>
        /// <param name="req"><see cref="CompareFaceLivenessRequest"/></param>
        /// <returns><see cref="CompareFaceLivenessResponse"/></returns>
        public Task<CompareFaceLivenessResponse> CompareFaceLiveness(CompareFaceLivenessRequest req)
        {
            return InternalRequestAsync<CompareFaceLivenessResponse>(req, "CompareFaceLiveness");
        }

        /// <summary>
        /// This API is used to determine whether a video contains a real person and compare the person in the video with a photo for online identity verification. By passing a video and a photo to the API, it first determines whether the video contains a real person. If so, it then determines whether the person in the video and the person in the uploaded photo are the same person, and returns the verification result.
        /// </summary>
        /// <param name="req"><see cref="CompareFaceLivenessRequest"/></param>
        /// <returns><see cref="CompareFaceLivenessResponse"/></returns>
        public CompareFaceLivenessResponse CompareFaceLivenessSync(CompareFaceLivenessRequest req)
        {
            return InternalRequestAsync<CompareFaceLivenessResponse>(req, "CompareFaceLiveness")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create an EKYC Webhook configuration.
        /// </summary>
        /// <param name="req"><see cref="CreateEKYCWebhookRequest"/></param>
        /// <returns><see cref="CreateEKYCWebhookResponse"/></returns>
        public Task<CreateEKYCWebhookResponse> CreateEKYCWebhook(CreateEKYCWebhookRequest req)
        {
            return InternalRequestAsync<CreateEKYCWebhookResponse>(req, "CreateEKYCWebhook");
        }

        /// <summary>
        /// This API is used to create an EKYC Webhook configuration.
        /// </summary>
        /// <param name="req"><see cref="CreateEKYCWebhookRequest"/></param>
        /// <returns><see cref="CreateEKYCWebhookResponse"/></returns>
        public CreateEKYCWebhookResponse CreateEKYCWebhookSync(CreateEKYCWebhookRequest req)
        {
            return InternalRequestAsync<CreateEKYCWebhookResponse>(req, "CreateEKYCWebhook")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to generate a temporary `UploadUrl` for uploading resource files (with the `HTTP PUT` method). After resource upload, `ResourceUrl` will be passed to the `TargetAction` API to complete the resource passing (specific fields vary by case). 
        /// The data will be stored in a COS bucket in the region specified by the parameter `Region` for two hours.
        /// </summary>
        /// <param name="req"><see cref="CreateUploadUrlRequest"/></param>
        /// <returns><see cref="CreateUploadUrlResponse"/></returns>
        public Task<CreateUploadUrlResponse> CreateUploadUrl(CreateUploadUrlRequest req)
        {
            return InternalRequestAsync<CreateUploadUrlResponse>(req, "CreateUploadUrl");
        }

        /// <summary>
        /// This API is used to generate a temporary `UploadUrl` for uploading resource files (with the `HTTP PUT` method). After resource upload, `ResourceUrl` will be passed to the `TargetAction` API to complete the resource passing (specific fields vary by case). 
        /// The data will be stored in a COS bucket in the region specified by the parameter `Region` for two hours.
        /// </summary>
        /// <param name="req"><see cref="CreateUploadUrlRequest"/></param>
        /// <returns><see cref="CreateUploadUrlResponse"/></returns>
        public CreateUploadUrlResponse CreateUploadUrlSync(CreateUploadUrlRequest req)
        {
            return InternalRequestAsync<CreateUploadUrlResponse>(req, "CreateUploadUrl")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API deletes the Webhook configuration.
        /// </summary>
        /// <param name="req"><see cref="DeleteEKYCWebhookRequest"/></param>
        /// <returns><see cref="DeleteEKYCWebhookResponse"/></returns>
        public Task<DeleteEKYCWebhookResponse> DeleteEKYCWebhook(DeleteEKYCWebhookRequest req)
        {
            return InternalRequestAsync<DeleteEKYCWebhookResponse>(req, "DeleteEKYCWebhook");
        }

        /// <summary>
        /// This API deletes the Webhook configuration.
        /// </summary>
        /// <param name="req"><see cref="DeleteEKYCWebhookRequest"/></param>
        /// <returns><see cref="DeleteEKYCWebhookResponse"/></returns>
        public DeleteEKYCWebhookResponse DeleteEKYCWebhookSync(DeleteEKYCWebhookRequest req)
        {
            return InternalRequestAsync<DeleteEKYCWebhookResponse>(req, "DeleteEKYCWebhook")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Based on multimodal AI large model algorithms, this API provides anti-attack detection capabilities for face images and videos. It can effectively identify highly realistic AIGC face swaps, high-definition recaptures, batch black-market attacks, watermarks, and other attack traces, enhancing the anti-counterfeiting security capabilities for images and videos.
        /// </summary>
        /// <param name="req"><see cref="DetectAIFakeFacesRequest"/></param>
        /// <returns><see cref="DetectAIFakeFacesResponse"/></returns>
        public Task<DetectAIFakeFacesResponse> DetectAIFakeFaces(DetectAIFakeFacesRequest req)
        {
            return InternalRequestAsync<DetectAIFakeFacesResponse>(req, "DetectAIFakeFaces");
        }

        /// <summary>
        /// Based on multimodal AI large model algorithms, this API provides anti-attack detection capabilities for face images and videos. It can effectively identify highly realistic AIGC face swaps, high-definition recaptures, batch black-market attacks, watermarks, and other attack traces, enhancing the anti-counterfeiting security capabilities for images and videos.
        /// </summary>
        /// <param name="req"><see cref="DetectAIFakeFacesRequest"/></param>
        /// <returns><see cref="DetectAIFakeFacesResponse"/></returns>
        public DetectAIFakeFacesResponse DetectAIFakeFacesSync(DetectAIFakeFacesRequest req)
        {
            return InternalRequestAsync<DetectAIFakeFacesResponse>(req, "DetectAIFakeFaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to detect liveness with the package generated by the liveness comparison (reflection-based) SDK, and to compare the person detected with that in the image passed in.
        /// The image and the data generated with the SDK must be stored in COS, and the region of the COS bucket must be same as that of requests made with this API. We recommend that you pass resources with upload link APIs.
        /// </summary>
        /// <param name="req"><see cref="DetectReflectLivenessAndCompareRequest"/></param>
        /// <returns><see cref="DetectReflectLivenessAndCompareResponse"/></returns>
        public Task<DetectReflectLivenessAndCompareResponse> DetectReflectLivenessAndCompare(DetectReflectLivenessAndCompareRequest req)
        {
            return InternalRequestAsync<DetectReflectLivenessAndCompareResponse>(req, "DetectReflectLivenessAndCompare");
        }

        /// <summary>
        /// This API is used to detect liveness with the package generated by the liveness comparison (reflection-based) SDK, and to compare the person detected with that in the image passed in.
        /// The image and the data generated with the SDK must be stored in COS, and the region of the COS bucket must be same as that of requests made with this API. We recommend that you pass resources with upload link APIs.
        /// </summary>
        /// <param name="req"><see cref="DetectReflectLivenessAndCompareRequest"/></param>
        /// <returns><see cref="DetectReflectLivenessAndCompareResponse"/></returns>
        public DetectReflectLivenessAndCompareResponse DetectReflectLivenessAndCompareSync(DetectReflectLivenessAndCompareRequest req)
        {
            return InternalRequestAsync<DetectReflectLivenessAndCompareResponse>(req, "DetectReflectLivenessAndCompare")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to generate an appropriate light sequence based on the information collected by the liveness comparison (reflection-based) SDK and pass the light sequence into the SDK to start the eKYC process.
        /// The data generated with the SDK must be stored in COS, and the region of the COS bucket must be same as that of requests made with this API. We recommend that you pass resources with upload link APIs.
        /// </summary>
        /// <param name="req"><see cref="GenerateReflectSequenceRequest"/></param>
        /// <returns><see cref="GenerateReflectSequenceResponse"/></returns>
        public Task<GenerateReflectSequenceResponse> GenerateReflectSequence(GenerateReflectSequenceRequest req)
        {
            return InternalRequestAsync<GenerateReflectSequenceResponse>(req, "GenerateReflectSequence");
        }

        /// <summary>
        /// This API is used to generate an appropriate light sequence based on the information collected by the liveness comparison (reflection-based) SDK and pass the light sequence into the SDK to start the eKYC process.
        /// The data generated with the SDK must be stored in COS, and the region of the COS bucket must be same as that of requests made with this API. We recommend that you pass resources with upload link APIs.
        /// </summary>
        /// <param name="req"><see cref="GenerateReflectSequenceRequest"/></param>
        /// <returns><see cref="GenerateReflectSequenceResponse"/></returns>
        public GenerateReflectSequenceResponse GenerateReflectSequenceSync(GenerateReflectSequenceRequest req)
        {
            return InternalRequestAsync<GenerateReflectSequenceResponse>(req, "GenerateReflectSequence")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Status change of continuous name list screening
        /// </summary>
        /// <param name="req"><see cref="GetAMLScreeningResultRequest"/></param>
        /// <returns><see cref="GetAMLScreeningResultResponse"/></returns>
        public Task<GetAMLScreeningResultResponse> GetAMLScreeningResult(GetAMLScreeningResultRequest req)
        {
            return InternalRequestAsync<GetAMLScreeningResultResponse>(req, "GetAMLScreeningResult");
        }

        /// <summary>
        /// Status change of continuous name list screening
        /// </summary>
        /// <param name="req"><see cref="GetAMLScreeningResultRequest"/></param>
        /// <returns><see cref="GetAMLScreeningResultResponse"/></returns>
        public GetAMLScreeningResultResponse GetAMLScreeningResultSync(GetAMLScreeningResultRequest req)
        {
            return InternalRequestAsync<GetAMLScreeningResultResponse>(req, "GetAMLScreeningResult")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get the verification result with the corresponding SDK token after the identity verification process is completed. The SDK token is valid for 72 hours (72*3600s) after generation and can be called multiple times.
        /// </summary>
        /// <param name="req"><see cref="GetFaceIdResultIntlRequest"/></param>
        /// <returns><see cref="GetFaceIdResultIntlResponse"/></returns>
        public Task<GetFaceIdResultIntlResponse> GetFaceIdResultIntl(GetFaceIdResultIntlRequest req)
        {
            return InternalRequestAsync<GetFaceIdResultIntlResponse>(req, "GetFaceIdResultIntl");
        }

        /// <summary>
        /// This API is used to get the verification result with the corresponding SDK token after the identity verification process is completed. The SDK token is valid for 72 hours (72*3600s) after generation and can be called multiple times.
        /// </summary>
        /// <param name="req"><see cref="GetFaceIdResultIntlRequest"/></param>
        /// <returns><see cref="GetFaceIdResultIntlResponse"/></returns>
        public GetFaceIdResultIntlResponse GetFaceIdResultIntlSync(GetFaceIdResultIntlRequest req)
        {
            return InternalRequestAsync<GetFaceIdResultIntlResponse>(req, "GetFaceIdResultIntl")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to apply for an SDK token before calling the selfie verification SDK each time. The SDK token is used throughout the eKYC process and to get the verification result after the verification is completed. A token is valid for one eKYC process only.
        /// </summary>
        /// <param name="req"><see cref="GetFaceIdTokenIntlRequest"/></param>
        /// <returns><see cref="GetFaceIdTokenIntlResponse"/></returns>
        public Task<GetFaceIdTokenIntlResponse> GetFaceIdTokenIntl(GetFaceIdTokenIntlRequest req)
        {
            return InternalRequestAsync<GetFaceIdTokenIntlResponse>(req, "GetFaceIdTokenIntl");
        }

        /// <summary>
        /// This API is used to apply for an SDK token before calling the selfie verification SDK each time. The SDK token is used throughout the eKYC process and to get the verification result after the verification is completed. A token is valid for one eKYC process only.
        /// </summary>
        /// <param name="req"><see cref="GetFaceIdTokenIntlRequest"/></param>
        /// <returns><see cref="GetFaceIdTokenIntlResponse"/></returns>
        public GetFaceIdTokenIntlResponse GetFaceIdTokenIntlSync(GetFaceIdTokenIntlRequest req)
        {
            return InternalRequestAsync<GetFaceIdTokenIntlResponse>(req, "GetFaceIdTokenIntl")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get the verification result with the corresponding token (SdkToken) after the liveness detection is completed. The token is valid for two hours after issuance and can be called multiple times.
        /// </summary>
        /// <param name="req"><see cref="GetLivenessResultRequest"/></param>
        /// <returns><see cref="GetLivenessResultResponse"/></returns>
        public Task<GetLivenessResultResponse> GetLivenessResult(GetLivenessResultRequest req)
        {
            return InternalRequestAsync<GetLivenessResultResponse>(req, "GetLivenessResult");
        }

        /// <summary>
        /// This API is used to get the verification result with the corresponding token (SdkToken) after the liveness detection is completed. The token is valid for two hours after issuance and can be called multiple times.
        /// </summary>
        /// <param name="req"><see cref="GetLivenessResultRequest"/></param>
        /// <returns><see cref="GetLivenessResultResponse"/></returns>
        public GetLivenessResultResponse GetLivenessResultSync(GetLivenessResultRequest req)
        {
            return InternalRequestAsync<GetLivenessResultResponse>(req, "GetLivenessResult")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API verifies NFC data. Pass in the NFCToken returned by the SDK, along with the document fields and portrait photo to be verified.The service automatically compares the information to verify with the decrypted document NFC data and outputs the verification result. The NFCToken generated by the SDK is valid for 10 minutes. The service is billed per query. 
        /// The service currently supports NFC recognition and verification of the following fields and portrait photos on Chinese mainland second-generation resident identity cards, exit-entry permits for traveling to and from Hong Kong and Macao, and international passports with an NFC chip: 
        /// 
        /// -Chinese mainland second-generation resident identity card: identity card number, name, sex, ethnicity, date of birth, address, issuing authority, validity start time, validity end time, portrait photo 
        /// -Exit-Entry Permit for Traveling to and from Hong Kong and Macao: ID number, name, sex, English name, issuing place, issuing authority, validity end time, date of birth, portrait photo, machine-readable code 
        /// -International passports with an NFC chip: passport number, name, nationality, sex, country or region code, validity start time, validity end time, date of birth, birth place, issuing place, issuing authority, portrait photo, machine-readable code
        /// </summary>
        /// <param name="req"><see cref="GetNFCResultRequest"/></param>
        /// <returns><see cref="GetNFCResultResponse"/></returns>
        public Task<GetNFCResultResponse> GetNFCResult(GetNFCResultRequest req)
        {
            return InternalRequestAsync<GetNFCResultResponse>(req, "GetNFCResult");
        }

        /// <summary>
        /// This API verifies NFC data. Pass in the NFCToken returned by the SDK, along with the document fields and portrait photo to be verified.The service automatically compares the information to verify with the decrypted document NFC data and outputs the verification result. The NFCToken generated by the SDK is valid for 10 minutes. The service is billed per query. 
        /// The service currently supports NFC recognition and verification of the following fields and portrait photos on Chinese mainland second-generation resident identity cards, exit-entry permits for traveling to and from Hong Kong and Macao, and international passports with an NFC chip: 
        /// 
        /// -Chinese mainland second-generation resident identity card: identity card number, name, sex, ethnicity, date of birth, address, issuing authority, validity start time, validity end time, portrait photo 
        /// -Exit-Entry Permit for Traveling to and from Hong Kong and Macao: ID number, name, sex, English name, issuing place, issuing authority, validity end time, date of birth, portrait photo, machine-readable code 
        /// -International passports with an NFC chip: passport number, name, nationality, sex, country or region code, validity start time, validity end time, date of birth, birth place, issuing place, issuing authority, portrait photo, machine-readable code
        /// </summary>
        /// <param name="req"><see cref="GetNFCResultRequest"/></param>
        /// <returns><see cref="GetNFCResultResponse"/></returns>
        public GetNFCResultResponse GetNFCResultSync(GetNFCResultRequest req)
        {
            return InternalRequestAsync<GetNFCResultResponse>(req, "GetNFCResult")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// NFC verification service: obtain Token information (valid for 10 minutes) for the NFC identify request. This API supports NFC recognition and verification of the following documents:
        /// 
        /// -Chinese mainland second-generation resident identity card
        /// -Exit-Entry Permit for Traveling to and from Hong Kong and Macao
        /// -International passports with an NFC chip
        /// </summary>
        /// <param name="req"><see cref="GetNFCTokenRequest"/></param>
        /// <returns><see cref="GetNFCTokenResponse"/></returns>
        public Task<GetNFCTokenResponse> GetNFCToken(GetNFCTokenRequest req)
        {
            return InternalRequestAsync<GetNFCTokenResponse>(req, "GetNFCToken");
        }

        /// <summary>
        /// NFC verification service: obtain Token information (valid for 10 minutes) for the NFC identify request. This API supports NFC recognition and verification of the following documents:
        /// 
        /// -Chinese mainland second-generation resident identity card
        /// -Exit-Entry Permit for Traveling to and from Hong Kong and Macao
        /// -International passports with an NFC chip
        /// </summary>
        /// <param name="req"><see cref="GetNFCTokenRequest"/></param>
        /// <returns><see cref="GetNFCTokenResponse"/></returns>
        public GetNFCTokenResponse GetNFCTokenSync(GetNFCTokenRequest req)
        {
            return InternalRequestAsync<GetNFCTokenResponse>(req, "GetNFCToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get the verification result with the corresponding token after the SDK-based verification is completed. The token is valid for three days after issuance and can be called multiple times.
        /// </summary>
        /// <param name="req"><see cref="GetSdkVerificationResultRequest"/></param>
        /// <returns><see cref="GetSdkVerificationResultResponse"/></returns>
        public Task<GetSdkVerificationResultResponse> GetSdkVerificationResult(GetSdkVerificationResultRequest req)
        {
            return InternalRequestAsync<GetSdkVerificationResultResponse>(req, "GetSdkVerificationResult");
        }

        /// <summary>
        /// This API is used to get the verification result with the corresponding token after the SDK-based verification is completed. The token is valid for three days after issuance and can be called multiple times.
        /// </summary>
        /// <param name="req"><see cref="GetSdkVerificationResultRequest"/></param>
        /// <returns><see cref="GetSdkVerificationResultResponse"/></returns>
        public GetSdkVerificationResultResponse GetSdkVerificationResultSync(GetSdkVerificationResultRequest req)
        {
            return InternalRequestAsync<GetSdkVerificationResultResponse>(req, "GetSdkVerificationResult")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// After completing the Web verification process, call this API with the verification token (BizToken) to query the verification result info. The BizToken is valid within three days (259,200 seconds) after application and can be called multiple times.
        /// </summary>
        /// <param name="req"><see cref="GetWebVerificationResultIntlRequest"/></param>
        /// <returns><see cref="GetWebVerificationResultIntlResponse"/></returns>
        public Task<GetWebVerificationResultIntlResponse> GetWebVerificationResultIntl(GetWebVerificationResultIntlRequest req)
        {
            return InternalRequestAsync<GetWebVerificationResultIntlResponse>(req, "GetWebVerificationResultIntl");
        }

        /// <summary>
        /// After completing the Web verification process, call this API with the verification token (BizToken) to query the verification result info. The BizToken is valid within three days (259,200 seconds) after application and can be called multiple times.
        /// </summary>
        /// <param name="req"><see cref="GetWebVerificationResultIntlRequest"/></param>
        /// <returns><see cref="GetWebVerificationResultIntlResponse"/></returns>
        public GetWebVerificationResultIntlResponse GetWebVerificationResultIntlSync(GetWebVerificationResultIntlRequest req)
        {
            return InternalRequestAsync<GetWebVerificationResultIntlResponse>(req, "GetWebVerificationResultIntl")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to validate the authenticity and consistency of the name and identity card number. You can provide the required verification information by manually inputting the name and identity card number or importing the ID card portrait side image.
        /// </summary>
        /// <param name="req"><see cref="IdCardOCRVerificationRequest"/></param>
        /// <returns><see cref="IdCardOCRVerificationResponse"/></returns>
        public Task<IdCardOCRVerificationResponse> IdCardOCRVerification(IdCardOCRVerificationRequest req)
        {
            return InternalRequestAsync<IdCardOCRVerificationResponse>(req, "IdCardOCRVerification");
        }

        /// <summary>
        /// This API is used to validate the authenticity and consistency of the name and identity card number. You can provide the required verification information by manually inputting the name and identity card number or importing the ID card portrait side image.
        /// </summary>
        /// <param name="req"><see cref="IdCardOCRVerificationRequest"/></param>
        /// <returns><see cref="IdCardOCRVerificationResponse"/></returns>
        public IdCardOCRVerificationResponse IdCardOCRVerificationSync(IdCardOCRVerificationRequest req)
        {
            return InternalRequestAsync<IdCardOCRVerificationResponse>(req, "IdCardOCRVerification")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to validate the authenticity and consistency of the name and identity card number.
        /// </summary>
        /// <param name="req"><see cref="IdCardVerificationRequest"/></param>
        /// <returns><see cref="IdCardVerificationResponse"/></returns>
        public Task<IdCardVerificationResponse> IdCardVerification(IdCardVerificationRequest req)
        {
            return InternalRequestAsync<IdCardVerificationResponse>(req, "IdCardVerification");
        }

        /// <summary>
        /// This API is used to validate the authenticity and consistency of the name and identity card number.
        /// </summary>
        /// <param name="req"><see cref="IdCardVerificationRequest"/></param>
        /// <returns><see cref="IdCardVerificationResponse"/></returns>
        public IdCardVerificationResponse IdCardVerificationSync(IdCardVerificationRequest req)
        {
            return InternalRequestAsync<IdCardVerificationResponse>(req, "IdCardVerification")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to judge whether the image passed in and the ID photo in the authoritative database belong to the same person based on the identity information.
        /// </summary>
        /// <param name="req"><see cref="ImageRecognitionV2Request"/></param>
        /// <returns><see cref="ImageRecognitionV2Response"/></returns>
        public Task<ImageRecognitionV2Response> ImageRecognitionV2(ImageRecognitionV2Request req)
        {
            return InternalRequestAsync<ImageRecognitionV2Response>(req, "ImageRecognitionV2");
        }

        /// <summary>
        /// This API is used to judge whether the image passed in and the ID photo in the authoritative database belong to the same person based on the identity information.
        /// </summary>
        /// <param name="req"><see cref="ImageRecognitionV2Request"/></param>
        /// <returns><see cref="ImageRecognitionV2Response"/></returns>
        public ImageRecognitionV2Response ImageRecognitionV2Sync(ImageRecognitionV2Request req)
        {
            return InternalRequestAsync<ImageRecognitionV2Response>(req, "ImageRecognitionV2")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API queries the list of Webhook configurations.
        /// </summary>
        /// <param name="req"><see cref="ListEKYCWebhooksRequest"/></param>
        /// <returns><see cref="ListEKYCWebhooksResponse"/></returns>
        public Task<ListEKYCWebhooksResponse> ListEKYCWebhooks(ListEKYCWebhooksRequest req)
        {
            return InternalRequestAsync<ListEKYCWebhooksResponse>(req, "ListEKYCWebhooks");
        }

        /// <summary>
        /// This API queries the list of Webhook configurations.
        /// </summary>
        /// <param name="req"><see cref="ListEKYCWebhooksRequest"/></param>
        /// <returns><see cref="ListEKYCWebhooksResponse"/></returns>
        public ListEKYCWebhooksResponse ListEKYCWebhooksSync(ListEKYCWebhooksRequest req)
        {
            return InternalRequestAsync<ListEKYCWebhooksResponse>(req, "ListEKYCWebhooks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to pass in a video and a photo, determine whether the person in the video is real, and if yes, then determine whether the person in the video is the same as that in the photo.
        /// This API on the legacy version will continue to serve existing users but will be unavailable to new users. We recommend you use `VideoLivenessCompare` for better service quality.
        /// </summary>
        /// <param name="req"><see cref="LivenessCompareRequest"/></param>
        /// <returns><see cref="LivenessCompareResponse"/></returns>
        public Task<LivenessCompareResponse> LivenessCompare(LivenessCompareRequest req)
        {
            return InternalRequestAsync<LivenessCompareResponse>(req, "LivenessCompare");
        }

        /// <summary>
        /// This API is used to pass in a video and a photo, determine whether the person in the video is real, and if yes, then determine whether the person in the video is the same as that in the photo.
        /// This API on the legacy version will continue to serve existing users but will be unavailable to new users. We recommend you use `VideoLivenessCompare` for better service quality.
        /// </summary>
        /// <param name="req"><see cref="LivenessCompareRequest"/></param>
        /// <returns><see cref="LivenessCompareResponse"/></returns>
        public LivenessCompareResponse LivenessCompareSync(LivenessCompareRequest req)
        {
            return InternalRequestAsync<LivenessCompareResponse>(req, "LivenessCompare")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the duration of a mobile number. Enter mobile number to query.
        /// </summary>
        /// <param name="req"><see cref="MobileNetworkTimeVerificationRequest"/></param>
        /// <returns><see cref="MobileNetworkTimeVerificationResponse"/></returns>
        public Task<MobileNetworkTimeVerificationResponse> MobileNetworkTimeVerification(MobileNetworkTimeVerificationRequest req)
        {
            return InternalRequestAsync<MobileNetworkTimeVerificationResponse>(req, "MobileNetworkTimeVerification");
        }

        /// <summary>
        /// This API is used to query the duration of a mobile number. Enter mobile number to query.
        /// </summary>
        /// <param name="req"><see cref="MobileNetworkTimeVerificationRequest"/></param>
        /// <returns><see cref="MobileNetworkTimeVerificationResponse"/></returns>
        public MobileNetworkTimeVerificationResponse MobileNetworkTimeVerificationSync(MobileNetworkTimeVerificationRequest req)
        {
            return InternalRequestAsync<MobileNetworkTimeVerificationResponse>(req, "MobileNetworkTimeVerification")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to verify phone number status. You can enter mobile number to query.
        /// </summary>
        /// <param name="req"><see cref="MobileStatusRequest"/></param>
        /// <returns><see cref="MobileStatusResponse"/></returns>
        public Task<MobileStatusResponse> MobileStatus(MobileStatusRequest req)
        {
            return InternalRequestAsync<MobileStatusResponse>(req, "MobileStatus");
        }

        /// <summary>
        /// This API is used to verify phone number status. You can enter mobile number to query.
        /// </summary>
        /// <param name="req"><see cref="MobileStatusRequest"/></param>
        /// <returns><see cref="MobileStatusResponse"/></returns>
        public MobileStatusResponse MobileStatusSync(MobileStatusRequest req)
        {
            return InternalRequestAsync<MobileStatusResponse>(req, "MobileStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to validate the authenticity and consistency of the mobile number, name, and identity card number. For details on supported mobile number segments, see the <a href="https://www.tencentcloud.com/document/product/1061/79689">carrier</a> document.
        /// </summary>
        /// <param name="req"><see cref="PhoneVerificationRequest"/></param>
        /// <returns><see cref="PhoneVerificationResponse"/></returns>
        public Task<PhoneVerificationResponse> PhoneVerification(PhoneVerificationRequest req)
        {
            return InternalRequestAsync<PhoneVerificationResponse>(req, "PhoneVerification");
        }

        /// <summary>
        /// This API is used to validate the authenticity and consistency of the mobile number, name, and identity card number. For details on supported mobile number segments, see the <a href="https://www.tencentcloud.com/document/product/1061/79689">carrier</a> document.
        /// </summary>
        /// <param name="req"><see cref="PhoneVerificationRequest"/></param>
        /// <returns><see cref="PhoneVerificationResponse"/></returns>
        public PhoneVerificationResponse PhoneVerificationSync(PhoneVerificationRequest req)
        {
            return InternalRequestAsync<PhoneVerificationResponse>(req, "PhoneVerification")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// AML list screening
        /// </summary>
        /// <param name="req"><see cref="RunAMLNameScreeningRequest"/></param>
        /// <returns><see cref="RunAMLNameScreeningResponse"/></returns>
        public Task<RunAMLNameScreeningResponse> RunAMLNameScreening(RunAMLNameScreeningRequest req)
        {
            return InternalRequestAsync<RunAMLNameScreeningResponse>(req, "RunAMLNameScreening");
        }

        /// <summary>
        /// AML list screening
        /// </summary>
        /// <param name="req"><see cref="RunAMLNameScreeningRequest"/></param>
        /// <returns><see cref="RunAMLNameScreeningResponse"/></returns>
        public RunAMLNameScreeningResponse RunAMLNameScreeningSync(RunAMLNameScreeningRequest req)
        {
            return InternalRequestAsync<RunAMLNameScreeningResponse>(req, "RunAMLNameScreening")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// AML list screening
        /// </summary>
        /// <param name="req"><see cref="UpdateAMLCustomerProfileRequest"/></param>
        /// <returns><see cref="UpdateAMLCustomerProfileResponse"/></returns>
        public Task<UpdateAMLCustomerProfileResponse> UpdateAMLCustomerProfile(UpdateAMLCustomerProfileRequest req)
        {
            return InternalRequestAsync<UpdateAMLCustomerProfileResponse>(req, "UpdateAMLCustomerProfile");
        }

        /// <summary>
        /// AML list screening
        /// </summary>
        /// <param name="req"><see cref="UpdateAMLCustomerProfileRequest"/></param>
        /// <returns><see cref="UpdateAMLCustomerProfileResponse"/></returns>
        public UpdateAMLCustomerProfileResponse UpdateAMLCustomerProfileSync(UpdateAMLCustomerProfileRequest req)
        {
            return InternalRequestAsync<UpdateAMLCustomerProfileResponse>(req, "UpdateAMLCustomerProfile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Continuous name list screening status change
        /// </summary>
        /// <param name="req"><see cref="UpdateAMLOngoingScreeningStatusRequest"/></param>
        /// <returns><see cref="UpdateAMLOngoingScreeningStatusResponse"/></returns>
        public Task<UpdateAMLOngoingScreeningStatusResponse> UpdateAMLOngoingScreeningStatus(UpdateAMLOngoingScreeningStatusRequest req)
        {
            return InternalRequestAsync<UpdateAMLOngoingScreeningStatusResponse>(req, "UpdateAMLOngoingScreeningStatus");
        }

        /// <summary>
        /// Continuous name list screening status change
        /// </summary>
        /// <param name="req"><see cref="UpdateAMLOngoingScreeningStatusRequest"/></param>
        /// <returns><see cref="UpdateAMLOngoingScreeningStatusResponse"/></returns>
        public UpdateAMLOngoingScreeningStatusResponse UpdateAMLOngoingScreeningStatusSync(UpdateAMLOngoingScreeningStatusRequest req)
        {
            return InternalRequestAsync<UpdateAMLOngoingScreeningStatusResponse>(req, "UpdateAMLOngoingScreeningStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to update Webhook configurations.
        /// </summary>
        /// <param name="req"><see cref="UpdateEKYCWebhookRequest"/></param>
        /// <returns><see cref="UpdateEKYCWebhookResponse"/></returns>
        public Task<UpdateEKYCWebhookResponse> UpdateEKYCWebhook(UpdateEKYCWebhookRequest req)
        {
            return InternalRequestAsync<UpdateEKYCWebhookResponse>(req, "UpdateEKYCWebhook");
        }

        /// <summary>
        /// This API is used to update Webhook configurations.
        /// </summary>
        /// <param name="req"><see cref="UpdateEKYCWebhookRequest"/></param>
        /// <returns><see cref="UpdateEKYCWebhookResponse"/></returns>
        public UpdateEKYCWebhookResponse UpdateEKYCWebhookSync(UpdateEKYCWebhookRequest req)
        {
            return InternalRequestAsync<UpdateEKYCWebhookResponse>(req, "UpdateEKYCWebhook")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to pass in URLs of a video and a photo, determine whether the person in the video is real, and if yes, then determine whether the person in the video is the same as that in the photo.
        /// </summary>
        /// <param name="req"><see cref="VideoLivenessCompareRequest"/></param>
        /// <returns><see cref="VideoLivenessCompareResponse"/></returns>
        public Task<VideoLivenessCompareResponse> VideoLivenessCompare(VideoLivenessCompareRequest req)
        {
            return InternalRequestAsync<VideoLivenessCompareResponse>(req, "VideoLivenessCompare");
        }

        /// <summary>
        /// This API is used to pass in URLs of a video and a photo, determine whether the person in the video is real, and if yes, then determine whether the person in the video is the same as that in the photo.
        /// </summary>
        /// <param name="req"><see cref="VideoLivenessCompareRequest"/></param>
        /// <returns><see cref="VideoLivenessCompareResponse"/></returns>
        public VideoLivenessCompareResponse VideoLivenessCompareSync(VideoLivenessCompareRequest req)
        {
            return InternalRequestAsync<VideoLivenessCompareResponse>(req, "VideoLivenessCompare")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
