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

namespace TencentCloud.Tcsas.V20250106
{

   using System.Threading.Tasks;
   using TencentCloud.Tcsas.V20250106.Models;

   public class TcsasClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "tcsas.intl.tencentcloudapi.com";
       private const string version = "2025-01-06";
       private const string sdkVersion = "SDK_NET_3.0.1444";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public TcsasClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.EN_US })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public TcsasClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// This API is used to add a team member.
        /// </summary>
        /// <param name="req"><see cref="AddTeamMemberRequest"/></param>
        /// <returns><see cref="AddTeamMemberResponse"/></returns>
        public Task<AddTeamMemberResponse> AddTeamMember(AddTeamMemberRequest req)
        {
            return InternalRequestAsync<AddTeamMemberResponse>(req, "AddTeamMember");
        }

        /// <summary>
        /// This API is used to add a team member.
        /// </summary>
        /// <param name="req"><see cref="AddTeamMemberRequest"/></param>
        /// <returns><see cref="AddTeamMemberResponse"/></returns>
        public AddTeamMemberResponse AddTeamMemberSync(AddTeamMemberRequest req)
        {
            return InternalRequestAsync<AddTeamMemberResponse>(req, "AddTeamMember")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to allow the superapp to approve the activation of mini program payment.
        /// </summary>
        /// <param name="req"><see cref="ApproveMNPPaymentEnableRequest"/></param>
        /// <returns><see cref="ApproveMNPPaymentEnableResponse"/></returns>
        public Task<ApproveMNPPaymentEnableResponse> ApproveMNPPaymentEnable(ApproveMNPPaymentEnableRequest req)
        {
            return InternalRequestAsync<ApproveMNPPaymentEnableResponse>(req, "ApproveMNPPaymentEnable");
        }

        /// <summary>
        /// This API is used to allow the superapp to approve the activation of mini program payment.
        /// </summary>
        /// <param name="req"><see cref="ApproveMNPPaymentEnableRequest"/></param>
        /// <returns><see cref="ApproveMNPPaymentEnableResponse"/></returns>
        public ApproveMNPPaymentEnableResponse ApproveMNPPaymentEnableSync(ApproveMNPPaymentEnableRequest req)
        {
            return InternalRequestAsync<ApproveMNPPaymentEnableResponse>(req, "ApproveMNPPaymentEnable")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to allow the superapp to approve the payment merchant binding request of a mini program team.
        /// </summary>
        /// <param name="req"><see cref="ApprovePaymentMerchantBindingRequest"/></param>
        /// <returns><see cref="ApprovePaymentMerchantBindingResponse"/></returns>
        public Task<ApprovePaymentMerchantBindingResponse> ApprovePaymentMerchantBinding(ApprovePaymentMerchantBindingRequest req)
        {
            return InternalRequestAsync<ApprovePaymentMerchantBindingResponse>(req, "ApprovePaymentMerchantBinding");
        }

        /// <summary>
        /// This API is used to allow the superapp to approve the payment merchant binding request of a mini program team.
        /// </summary>
        /// <param name="req"><see cref="ApprovePaymentMerchantBindingRequest"/></param>
        /// <returns><see cref="ApprovePaymentMerchantBindingResponse"/></returns>
        public ApprovePaymentMerchantBindingResponse ApprovePaymentMerchantBindingSync(ApprovePaymentMerchantBindingRequest req)
        {
            return InternalRequestAsync<ApprovePaymentMerchantBindingResponse>(req, "ApprovePaymentMerchantBinding")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to change the bound payment merchant.
        /// </summary>
        /// <param name="req"><see cref="ChangePaymentBoundMerchantRequest"/></param>
        /// <returns><see cref="ChangePaymentBoundMerchantResponse"/></returns>
        public Task<ChangePaymentBoundMerchantResponse> ChangePaymentBoundMerchant(ChangePaymentBoundMerchantRequest req)
        {
            return InternalRequestAsync<ChangePaymentBoundMerchantResponse>(req, "ChangePaymentBoundMerchant");
        }

        /// <summary>
        /// This API is used to change the bound payment merchant.
        /// </summary>
        /// <param name="req"><see cref="ChangePaymentBoundMerchantRequest"/></param>
        /// <returns><see cref="ChangePaymentBoundMerchantResponse"/></returns>
        public ChangePaymentBoundMerchantResponse ChangePaymentBoundMerchantSync(ChangePaymentBoundMerchantRequest req)
        {
            return InternalRequestAsync<ChangePaymentBoundMerchantResponse>(req, "ChangePaymentBoundMerchant")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to configure the preview of a mini game.
        /// </summary>
        /// <param name="req"><see cref="ConfigureMNGPreviewRequest"/></param>
        /// <returns><see cref="ConfigureMNGPreviewResponse"/></returns>
        public Task<ConfigureMNGPreviewResponse> ConfigureMNGPreview(ConfigureMNGPreviewRequest req)
        {
            return InternalRequestAsync<ConfigureMNGPreviewResponse>(req, "ConfigureMNGPreview");
        }

        /// <summary>
        /// This API is used to configure the preview of a mini game.
        /// </summary>
        /// <param name="req"><see cref="ConfigureMNGPreviewRequest"/></param>
        /// <returns><see cref="ConfigureMNGPreviewResponse"/></returns>
        public ConfigureMNGPreviewResponse ConfigureMNGPreviewSync(ConfigureMNGPreviewRequest req)
        {
            return InternalRequestAsync<ConfigureMNGPreviewResponse>(req, "ConfigureMNGPreview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to configure the preview of a mini program.
        /// </summary>
        /// <param name="req"><see cref="ConfigureMNPPreviewRequest"/></param>
        /// <returns><see cref="ConfigureMNPPreviewResponse"/></returns>
        public Task<ConfigureMNPPreviewResponse> ConfigureMNPPreview(ConfigureMNPPreviewRequest req)
        {
            return InternalRequestAsync<ConfigureMNPPreviewResponse>(req, "ConfigureMNPPreview");
        }

        /// <summary>
        /// This API is used to configure the preview of a mini program.
        /// </summary>
        /// <param name="req"><see cref="ConfigureMNPPreviewRequest"/></param>
        /// <returns><see cref="ConfigureMNPPreviewResponse"/></returns>
        public ConfigureMNPPreviewResponse ConfigureMNPPreviewSync(ConfigureMNPPreviewRequest req)
        {
            return InternalRequestAsync<ConfigureMNPPreviewResponse>(req, "ConfigureMNPPreview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a superapp.
        /// </summary>
        /// <param name="req"><see cref="CreateApplicationRequest"/></param>
        /// <returns><see cref="CreateApplicationResponse"/></returns>
        public Task<CreateApplicationResponse> CreateApplication(CreateApplicationRequest req)
        {
            return InternalRequestAsync<CreateApplicationResponse>(req, "CreateApplication");
        }

        /// <summary>
        /// This API is used to create a superapp.
        /// </summary>
        /// <param name="req"><see cref="CreateApplicationRequest"/></param>
        /// <returns><see cref="CreateApplicationResponse"/></returns>
        public CreateApplicationResponse CreateApplicationSync(CreateApplicationRequest req)
        {
            return InternalRequestAsync<CreateApplicationResponse>(req, "CreateApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create the configuration for a specified superapp.
        /// </summary>
        /// <param name="req"><see cref="CreateApplicationConfigRequest"/></param>
        /// <returns><see cref="CreateApplicationConfigResponse"/></returns>
        public Task<CreateApplicationConfigResponse> CreateApplicationConfig(CreateApplicationConfigRequest req)
        {
            return InternalRequestAsync<CreateApplicationConfigResponse>(req, "CreateApplicationConfig");
        }

        /// <summary>
        /// This API is used to create the configuration for a specified superapp.
        /// </summary>
        /// <param name="req"><see cref="CreateApplicationConfigRequest"/></param>
        /// <returns><see cref="CreateApplicationConfigResponse"/></returns>
        public CreateApplicationConfigResponse CreateApplicationConfigSync(CreateApplicationConfigRequest req)
        {
            return InternalRequestAsync<CreateApplicationConfigResponse>(req, "CreateApplicationConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a superapp sensitive API.
        /// </summary>
        /// <param name="req"><see cref="CreateApplicationSensitiveAPIRequest"/></param>
        /// <returns><see cref="CreateApplicationSensitiveAPIResponse"/></returns>
        public Task<CreateApplicationSensitiveAPIResponse> CreateApplicationSensitiveAPI(CreateApplicationSensitiveAPIRequest req)
        {
            return InternalRequestAsync<CreateApplicationSensitiveAPIResponse>(req, "CreateApplicationSensitiveAPI");
        }

        /// <summary>
        /// This API is used to create a superapp sensitive API.
        /// </summary>
        /// <param name="req"><see cref="CreateApplicationSensitiveAPIRequest"/></param>
        /// <returns><see cref="CreateApplicationSensitiveAPIResponse"/></returns>
        public CreateApplicationSensitiveAPIResponse CreateApplicationSensitiveAPISync(CreateApplicationSensitiveAPIRequest req)
        {
            return InternalRequestAsync<CreateApplicationSensitiveAPIResponse>(req, "CreateApplicationSensitiveAPI")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a global domain allowlist or blocklist.
        /// </summary>
        /// <param name="req"><see cref="CreateGlobalDomainACLRequest"/></param>
        /// <returns><see cref="CreateGlobalDomainACLResponse"/></returns>
        public Task<CreateGlobalDomainACLResponse> CreateGlobalDomainACL(CreateGlobalDomainACLRequest req)
        {
            return InternalRequestAsync<CreateGlobalDomainACLResponse>(req, "CreateGlobalDomainACL");
        }

        /// <summary>
        /// This API is used to create a global domain allowlist or blocklist.
        /// </summary>
        /// <param name="req"><see cref="CreateGlobalDomainACLRequest"/></param>
        /// <returns><see cref="CreateGlobalDomainACLResponse"/></returns>
        public CreateGlobalDomainACLResponse CreateGlobalDomainACLSync(CreateGlobalDomainACLRequest req)
        {
            return InternalRequestAsync<CreateGlobalDomainACLResponse>(req, "CreateGlobalDomainACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a mini game.
        /// </summary>
        /// <param name="req"><see cref="CreateMNGRequest"/></param>
        /// <returns><see cref="CreateMNGResponse"/></returns>
        public Task<CreateMNGResponse> CreateMNG(CreateMNGRequest req)
        {
            return InternalRequestAsync<CreateMNGResponse>(req, "CreateMNG");
        }

        /// <summary>
        /// This API is used to create a mini game.
        /// </summary>
        /// <param name="req"><see cref="CreateMNGRequest"/></param>
        /// <returns><see cref="CreateMNGResponse"/></returns>
        public CreateMNGResponse CreateMNGSync(CreateMNGRequest req)
        {
            return InternalRequestAsync<CreateMNGResponse>(req, "CreateMNG")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a mini game secret key.
        /// </summary>
        /// <param name="req"><see cref="CreateMNGAppSecretRequest"/></param>
        /// <returns><see cref="CreateMNGAppSecretResponse"/></returns>
        public Task<CreateMNGAppSecretResponse> CreateMNGAppSecret(CreateMNGAppSecretRequest req)
        {
            return InternalRequestAsync<CreateMNGAppSecretResponse>(req, "CreateMNGAppSecret");
        }

        /// <summary>
        /// This API is used to create a mini game secret key.
        /// </summary>
        /// <param name="req"><see cref="CreateMNGAppSecretRequest"/></param>
        /// <returns><see cref="CreateMNGAppSecretResponse"/></returns>
        public CreateMNGAppSecretResponse CreateMNGAppSecretSync(CreateMNGAppSecretRequest req)
        {
            return InternalRequestAsync<CreateMNGAppSecretResponse>(req, "CreateMNGAppSecret")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a mini game approval request.
        /// </summary>
        /// <param name="req"><see cref="CreateMNGApprovalRequest"/></param>
        /// <returns><see cref="CreateMNGApprovalResponse"/></returns>
        public Task<CreateMNGApprovalResponse> CreateMNGApproval(CreateMNGApprovalRequest req)
        {
            return InternalRequestAsync<CreateMNGApprovalResponse>(req, "CreateMNGApproval");
        }

        /// <summary>
        /// This API is used to create a mini game approval request.
        /// </summary>
        /// <param name="req"><see cref="CreateMNGApprovalRequest"/></param>
        /// <returns><see cref="CreateMNGApprovalResponse"/></returns>
        public CreateMNGApprovalResponse CreateMNGApprovalSync(CreateMNGApprovalRequest req)
        {
            return InternalRequestAsync<CreateMNGApprovalResponse>(req, "CreateMNGApproval")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a domain allowlist/blocklist for a mini game.
        /// </summary>
        /// <param name="req"><see cref="CreateMNGDomainACLRequest"/></param>
        /// <returns><see cref="CreateMNGDomainACLResponse"/></returns>
        public Task<CreateMNGDomainACLResponse> CreateMNGDomainACL(CreateMNGDomainACLRequest req)
        {
            return InternalRequestAsync<CreateMNGDomainACLResponse>(req, "CreateMNGDomainACL");
        }

        /// <summary>
        /// This API is used to create a domain allowlist/blocklist for a mini game.
        /// </summary>
        /// <param name="req"><see cref="CreateMNGDomainACLRequest"/></param>
        /// <returns><see cref="CreateMNGDomainACLResponse"/></returns>
        public CreateMNGDomainACLResponse CreateMNGDomainACLSync(CreateMNGDomainACLRequest req)
        {
            return InternalRequestAsync<CreateMNGDomainACLResponse>(req, "CreateMNGDomainACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a permission request to allow a mini game to call sensitive APIs.
        /// </summary>
        /// <param name="req"><see cref="CreateMNGSensitiveAPIPermissionApprovalRequest"/></param>
        /// <returns><see cref="CreateMNGSensitiveAPIPermissionApprovalResponse"/></returns>
        public Task<CreateMNGSensitiveAPIPermissionApprovalResponse> CreateMNGSensitiveAPIPermissionApproval(CreateMNGSensitiveAPIPermissionApprovalRequest req)
        {
            return InternalRequestAsync<CreateMNGSensitiveAPIPermissionApprovalResponse>(req, "CreateMNGSensitiveAPIPermissionApproval");
        }

        /// <summary>
        /// This API is used to create a permission request to allow a mini game to call sensitive APIs.
        /// </summary>
        /// <param name="req"><see cref="CreateMNGSensitiveAPIPermissionApprovalRequest"/></param>
        /// <returns><see cref="CreateMNGSensitiveAPIPermissionApprovalResponse"/></returns>
        public CreateMNGSensitiveAPIPermissionApprovalResponse CreateMNGSensitiveAPIPermissionApprovalSync(CreateMNGSensitiveAPIPermissionApprovalRequest req)
        {
            return InternalRequestAsync<CreateMNGSensitiveAPIPermissionApprovalResponse>(req, "CreateMNGSensitiveAPIPermissionApproval")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a mini game subscription message template.
        /// </summary>
        /// <param name="req"><see cref="CreateMNGSubscribeMessageTemplateRequest"/></param>
        /// <returns><see cref="CreateMNGSubscribeMessageTemplateResponse"/></returns>
        public Task<CreateMNGSubscribeMessageTemplateResponse> CreateMNGSubscribeMessageTemplate(CreateMNGSubscribeMessageTemplateRequest req)
        {
            return InternalRequestAsync<CreateMNGSubscribeMessageTemplateResponse>(req, "CreateMNGSubscribeMessageTemplate");
        }

        /// <summary>
        /// This API is used to create a mini game subscription message template.
        /// </summary>
        /// <param name="req"><see cref="CreateMNGSubscribeMessageTemplateRequest"/></param>
        /// <returns><see cref="CreateMNGSubscribeMessageTemplateResponse"/></returns>
        public CreateMNGSubscribeMessageTemplateResponse CreateMNGSubscribeMessageTemplateSync(CreateMNGSubscribeMessageTemplateRequest req)
        {
            return InternalRequestAsync<CreateMNGSubscribeMessageTemplateResponse>(req, "CreateMNGSubscribeMessageTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a mini game version.
        /// </summary>
        /// <param name="req"><see cref="CreateMNGVersionRequest"/></param>
        /// <returns><see cref="CreateMNGVersionResponse"/></returns>
        public Task<CreateMNGVersionResponse> CreateMNGVersion(CreateMNGVersionRequest req)
        {
            return InternalRequestAsync<CreateMNGVersionResponse>(req, "CreateMNGVersion");
        }

        /// <summary>
        /// This API is used to create a mini game version.
        /// </summary>
        /// <param name="req"><see cref="CreateMNGVersionRequest"/></param>
        /// <returns><see cref="CreateMNGVersionResponse"/></returns>
        public CreateMNGVersionResponse CreateMNGVersionSync(CreateMNGVersionRequest req)
        {
            return InternalRequestAsync<CreateMNGVersionResponse>(req, "CreateMNGVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a mini program.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPRequest"/></param>
        /// <returns><see cref="CreateMNPResponse"/></returns>
        public Task<CreateMNPResponse> CreateMNP(CreateMNPRequest req)
        {
            return InternalRequestAsync<CreateMNPResponse>(req, "CreateMNP");
        }

        /// <summary>
        /// This API is used to create a mini program.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPRequest"/></param>
        /// <returns><see cref="CreateMNPResponse"/></returns>
        public CreateMNPResponse CreateMNPSync(CreateMNPRequest req)
        {
            return InternalRequestAsync<CreateMNPResponse>(req, "CreateMNP")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to generate a mini program secret key.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPAppSecretRequest"/></param>
        /// <returns><see cref="CreateMNPAppSecretResponse"/></returns>
        public Task<CreateMNPAppSecretResponse> CreateMNPAppSecret(CreateMNPAppSecretRequest req)
        {
            return InternalRequestAsync<CreateMNPAppSecretResponse>(req, "CreateMNPAppSecret");
        }

        /// <summary>
        /// This API is used to generate a mini program secret key.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPAppSecretRequest"/></param>
        /// <returns><see cref="CreateMNPAppSecretResponse"/></returns>
        public CreateMNPAppSecretResponse CreateMNPAppSecretSync(CreateMNPAppSecretRequest req)
        {
            return InternalRequestAsync<CreateMNPAppSecretResponse>(req, "CreateMNPAppSecret")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a mini program approval request.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPApprovalRequest"/></param>
        /// <returns><see cref="CreateMNPApprovalResponse"/></returns>
        public Task<CreateMNPApprovalResponse> CreateMNPApproval(CreateMNPApprovalRequest req)
        {
            return InternalRequestAsync<CreateMNPApprovalResponse>(req, "CreateMNPApproval");
        }

        /// <summary>
        /// This API is used to create a mini program approval request.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPApprovalRequest"/></param>
        /// <returns><see cref="CreateMNPApprovalResponse"/></returns>
        public CreateMNPApprovalResponse CreateMNPApprovalSync(CreateMNPApprovalRequest req)
        {
            return InternalRequestAsync<CreateMNPApprovalResponse>(req, "CreateMNPApproval")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a domain allowlist/blocklist for a mini program.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPDomainACLRequest"/></param>
        /// <returns><see cref="CreateMNPDomainACLResponse"/></returns>
        public Task<CreateMNPDomainACLResponse> CreateMNPDomainACL(CreateMNPDomainACLRequest req)
        {
            return InternalRequestAsync<CreateMNPDomainACLResponse>(req, "CreateMNPDomainACL");
        }

        /// <summary>
        /// This API is used to create a domain allowlist/blocklist for a mini program.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPDomainACLRequest"/></param>
        /// <returns><see cref="CreateMNPDomainACLResponse"/></returns>
        public CreateMNPDomainACLResponse CreateMNPDomainACLSync(CreateMNPDomainACLRequest req)
        {
            return InternalRequestAsync<CreateMNPDomainACLResponse>(req, "CreateMNPDomainACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a package secret key for a mini program or mini game.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPSecretKeyRequest"/></param>
        /// <returns><see cref="CreateMNPSecretKeyResponse"/></returns>
        public Task<CreateMNPSecretKeyResponse> CreateMNPSecretKey(CreateMNPSecretKeyRequest req)
        {
            return InternalRequestAsync<CreateMNPSecretKeyResponse>(req, "CreateMNPSecretKey");
        }

        /// <summary>
        /// This API is used to create a package secret key for a mini program or mini game.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPSecretKeyRequest"/></param>
        /// <returns><see cref="CreateMNPSecretKeyResponse"/></returns>
        public CreateMNPSecretKeyResponse CreateMNPSecretKeySync(CreateMNPSecretKeyRequest req)
        {
            return InternalRequestAsync<CreateMNPSecretKeyResponse>(req, "CreateMNPSecretKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a permission request to allow a mini program to call sensitive APIs.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPSensitiveAPIPermissionApprovalRequest"/></param>
        /// <returns><see cref="CreateMNPSensitiveAPIPermissionApprovalResponse"/></returns>
        public Task<CreateMNPSensitiveAPIPermissionApprovalResponse> CreateMNPSensitiveAPIPermissionApproval(CreateMNPSensitiveAPIPermissionApprovalRequest req)
        {
            return InternalRequestAsync<CreateMNPSensitiveAPIPermissionApprovalResponse>(req, "CreateMNPSensitiveAPIPermissionApproval");
        }

        /// <summary>
        /// This API is used to create a permission request to allow a mini program to call sensitive APIs.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPSensitiveAPIPermissionApprovalRequest"/></param>
        /// <returns><see cref="CreateMNPSensitiveAPIPermissionApprovalResponse"/></returns>
        public CreateMNPSensitiveAPIPermissionApprovalResponse CreateMNPSensitiveAPIPermissionApprovalSync(CreateMNPSensitiveAPIPermissionApprovalRequest req)
        {
            return InternalRequestAsync<CreateMNPSensitiveAPIPermissionApprovalResponse>(req, "CreateMNPSensitiveAPIPermissionApproval")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a mini program subscription message template.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPSubscribeMessageTemplateRequest"/></param>
        /// <returns><see cref="CreateMNPSubscribeMessageTemplateResponse"/></returns>
        public Task<CreateMNPSubscribeMessageTemplateResponse> CreateMNPSubscribeMessageTemplate(CreateMNPSubscribeMessageTemplateRequest req)
        {
            return InternalRequestAsync<CreateMNPSubscribeMessageTemplateResponse>(req, "CreateMNPSubscribeMessageTemplate");
        }

        /// <summary>
        /// This API is used to create a mini program subscription message template.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPSubscribeMessageTemplateRequest"/></param>
        /// <returns><see cref="CreateMNPSubscribeMessageTemplateResponse"/></returns>
        public CreateMNPSubscribeMessageTemplateResponse CreateMNPSubscribeMessageTemplateSync(CreateMNPSubscribeMessageTemplateRequest req)
        {
            return InternalRequestAsync<CreateMNPSubscribeMessageTemplateResponse>(req, "CreateMNPSubscribeMessageTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a mini program version.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPVersionRequest"/></param>
        /// <returns><see cref="CreateMNPVersionResponse"/></returns>
        public Task<CreateMNPVersionResponse> CreateMNPVersion(CreateMNPVersionRequest req)
        {
            return InternalRequestAsync<CreateMNPVersionResponse>(req, "CreateMNPVersion");
        }

        /// <summary>
        /// This API is used to create a mini program version.
        /// </summary>
        /// <param name="req"><see cref="CreateMNPVersionRequest"/></param>
        /// <returns><see cref="CreateMNPVersionResponse"/></returns>
        public CreateMNPVersionResponse CreateMNPVersionSync(CreateMNPVersionRequest req)
        {
            return InternalRequestAsync<CreateMNPVersionResponse>(req, "CreateMNPVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain the encryption key.
        /// </summary>
        /// <param name="req"><see cref="CreatePresetKeyRequest"/></param>
        /// <returns><see cref="CreatePresetKeyResponse"/></returns>
        public Task<CreatePresetKeyResponse> CreatePresetKey(CreatePresetKeyRequest req)
        {
            return InternalRequestAsync<CreatePresetKeyResponse>(req, "CreatePresetKey");
        }

        /// <summary>
        /// This API is used to obtain the encryption key.
        /// </summary>
        /// <param name="req"><see cref="CreatePresetKeyRequest"/></param>
        /// <returns><see cref="CreatePresetKeyResponse"/></returns>
        public CreatePresetKeyResponse CreatePresetKeySync(CreatePresetKeyRequest req)
        {
            return InternalRequestAsync<CreatePresetKeyResponse>(req, "CreatePresetKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a team.
        /// </summary>
        /// <param name="req"><see cref="CreateTeamRequest"/></param>
        /// <returns><see cref="CreateTeamResponse"/></returns>
        public Task<CreateTeamResponse> CreateTeam(CreateTeamRequest req)
        {
            return InternalRequestAsync<CreateTeamResponse>(req, "CreateTeam");
        }

        /// <summary>
        /// This API is used to create a team.
        /// </summary>
        /// <param name="req"><see cref="CreateTeamRequest"/></param>
        /// <returns><see cref="CreateTeamResponse"/></returns>
        public CreateTeamResponse CreateTeamSync(CreateTeamRequest req)
        {
            return InternalRequestAsync<CreateTeamResponse>(req, "CreateTeam")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a user.
        /// </summary>
        /// <param name="req"><see cref="CreateUserRequest"/></param>
        /// <returns><see cref="CreateUserResponse"/></returns>
        public Task<CreateUserResponse> CreateUser(CreateUserRequest req)
        {
            return InternalRequestAsync<CreateUserResponse>(req, "CreateUser");
        }

        /// <summary>
        /// This API is used to create a user.
        /// </summary>
        /// <param name="req"><see cref="CreateUserRequest"/></param>
        /// <returns><see cref="CreateUserResponse"/></returns>
        public CreateUserResponse CreateUserSync(CreateUserRequest req)
        {
            return InternalRequestAsync<CreateUserResponse>(req, "CreateUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a superapp.
        /// </summary>
        /// <param name="req"><see cref="DeleteApplicationRequest"/></param>
        /// <returns><see cref="DeleteApplicationResponse"/></returns>
        public Task<DeleteApplicationResponse> DeleteApplication(DeleteApplicationRequest req)
        {
            return InternalRequestAsync<DeleteApplicationResponse>(req, "DeleteApplication");
        }

        /// <summary>
        /// This API is used to delete a superapp.
        /// </summary>
        /// <param name="req"><see cref="DeleteApplicationRequest"/></param>
        /// <returns><see cref="DeleteApplicationResponse"/></returns>
        public DeleteApplicationResponse DeleteApplicationSync(DeleteApplicationRequest req)
        {
            return InternalRequestAsync<DeleteApplicationResponse>(req, "DeleteApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a superapp sensitive API.
        /// </summary>
        /// <param name="req"><see cref="DeleteApplicationSensitiveAPIRequest"/></param>
        /// <returns><see cref="DeleteApplicationSensitiveAPIResponse"/></returns>
        public Task<DeleteApplicationSensitiveAPIResponse> DeleteApplicationSensitiveAPI(DeleteApplicationSensitiveAPIRequest req)
        {
            return InternalRequestAsync<DeleteApplicationSensitiveAPIResponse>(req, "DeleteApplicationSensitiveAPI");
        }

        /// <summary>
        /// This API is used to delete a superapp sensitive API.
        /// </summary>
        /// <param name="req"><see cref="DeleteApplicationSensitiveAPIRequest"/></param>
        /// <returns><see cref="DeleteApplicationSensitiveAPIResponse"/></returns>
        public DeleteApplicationSensitiveAPIResponse DeleteApplicationSensitiveAPISync(DeleteApplicationSensitiveAPIRequest req)
        {
            return InternalRequestAsync<DeleteApplicationSensitiveAPIResponse>(req, "DeleteApplicationSensitiveAPI")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete domains from the allowlist or blocklist.
        /// </summary>
        /// <param name="req"><see cref="DeleteGlobalDomainRequest"/></param>
        /// <returns><see cref="DeleteGlobalDomainResponse"/></returns>
        public Task<DeleteGlobalDomainResponse> DeleteGlobalDomain(DeleteGlobalDomainRequest req)
        {
            return InternalRequestAsync<DeleteGlobalDomainResponse>(req, "DeleteGlobalDomain");
        }

        /// <summary>
        /// This API is used to delete domains from the allowlist or blocklist.
        /// </summary>
        /// <param name="req"><see cref="DeleteGlobalDomainRequest"/></param>
        /// <returns><see cref="DeleteGlobalDomainResponse"/></returns>
        public DeleteGlobalDomainResponse DeleteGlobalDomainSync(DeleteGlobalDomainRequest req)
        {
            return InternalRequestAsync<DeleteGlobalDomainResponse>(req, "DeleteGlobalDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a mini game.
        /// </summary>
        /// <param name="req"><see cref="DeleteMNGRequest"/></param>
        /// <returns><see cref="DeleteMNGResponse"/></returns>
        public Task<DeleteMNGResponse> DeleteMNG(DeleteMNGRequest req)
        {
            return InternalRequestAsync<DeleteMNGResponse>(req, "DeleteMNG");
        }

        /// <summary>
        /// This API is used to delete a mini game.
        /// </summary>
        /// <param name="req"><see cref="DeleteMNGRequest"/></param>
        /// <returns><see cref="DeleteMNGResponse"/></returns>
        public DeleteMNGResponse DeleteMNGSync(DeleteMNGRequest req)
        {
            return InternalRequestAsync<DeleteMNGResponse>(req, "DeleteMNG")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a mini game subscription message template.
        /// </summary>
        /// <param name="req"><see cref="DeleteMNGSubscribeMessageTemplateRequest"/></param>
        /// <returns><see cref="DeleteMNGSubscribeMessageTemplateResponse"/></returns>
        public Task<DeleteMNGSubscribeMessageTemplateResponse> DeleteMNGSubscribeMessageTemplate(DeleteMNGSubscribeMessageTemplateRequest req)
        {
            return InternalRequestAsync<DeleteMNGSubscribeMessageTemplateResponse>(req, "DeleteMNGSubscribeMessageTemplate");
        }

        /// <summary>
        /// This API is used to delete a mini game subscription message template.
        /// </summary>
        /// <param name="req"><see cref="DeleteMNGSubscribeMessageTemplateRequest"/></param>
        /// <returns><see cref="DeleteMNGSubscribeMessageTemplateResponse"/></returns>
        public DeleteMNGSubscribeMessageTemplateResponse DeleteMNGSubscribeMessageTemplateSync(DeleteMNGSubscribeMessageTemplateRequest req)
        {
            return InternalRequestAsync<DeleteMNGSubscribeMessageTemplateResponse>(req, "DeleteMNGSubscribeMessageTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a mini program.
        /// </summary>
        /// <param name="req"><see cref="DeleteMNPRequest"/></param>
        /// <returns><see cref="DeleteMNPResponse"/></returns>
        public Task<DeleteMNPResponse> DeleteMNP(DeleteMNPRequest req)
        {
            return InternalRequestAsync<DeleteMNPResponse>(req, "DeleteMNP");
        }

        /// <summary>
        /// This API is used to delete a mini program.
        /// </summary>
        /// <param name="req"><see cref="DeleteMNPRequest"/></param>
        /// <returns><see cref="DeleteMNPResponse"/></returns>
        public DeleteMNPResponse DeleteMNPSync(DeleteMNPRequest req)
        {
            return InternalRequestAsync<DeleteMNPResponse>(req, "DeleteMNP")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a mini program subscription message template.
        /// </summary>
        /// <param name="req"><see cref="DeleteMNPSubscribeMessageTemplateRequest"/></param>
        /// <returns><see cref="DeleteMNPSubscribeMessageTemplateResponse"/></returns>
        public Task<DeleteMNPSubscribeMessageTemplateResponse> DeleteMNPSubscribeMessageTemplate(DeleteMNPSubscribeMessageTemplateRequest req)
        {
            return InternalRequestAsync<DeleteMNPSubscribeMessageTemplateResponse>(req, "DeleteMNPSubscribeMessageTemplate");
        }

        /// <summary>
        /// This API is used to delete a mini program subscription message template.
        /// </summary>
        /// <param name="req"><see cref="DeleteMNPSubscribeMessageTemplateRequest"/></param>
        /// <returns><see cref="DeleteMNPSubscribeMessageTemplateResponse"/></returns>
        public DeleteMNPSubscribeMessageTemplateResponse DeleteMNPSubscribeMessageTemplateSync(DeleteMNPSubscribeMessageTemplateRequest req)
        {
            return InternalRequestAsync<DeleteMNPSubscribeMessageTemplateResponse>(req, "DeleteMNPSubscribeMessageTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to deletes a team.
        /// </summary>
        /// <param name="req"><see cref="DeleteTeamRequest"/></param>
        /// <returns><see cref="DeleteTeamResponse"/></returns>
        public Task<DeleteTeamResponse> DeleteTeam(DeleteTeamRequest req)
        {
            return InternalRequestAsync<DeleteTeamResponse>(req, "DeleteTeam");
        }

        /// <summary>
        /// This API is used to deletes a team.
        /// </summary>
        /// <param name="req"><see cref="DeleteTeamRequest"/></param>
        /// <returns><see cref="DeleteTeamResponse"/></returns>
        public DeleteTeamResponse DeleteTeamSync(DeleteTeamRequest req)
        {
            return InternalRequestAsync<DeleteTeamResponse>(req, "DeleteTeam")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a team member.
        /// </summary>
        /// <param name="req"><see cref="DeleteTeamMemberRequest"/></param>
        /// <returns><see cref="DeleteTeamMemberResponse"/></returns>
        public Task<DeleteTeamMemberResponse> DeleteTeamMember(DeleteTeamMemberRequest req)
        {
            return InternalRequestAsync<DeleteTeamMemberResponse>(req, "DeleteTeamMember");
        }

        /// <summary>
        /// This API is used to delete a team member.
        /// </summary>
        /// <param name="req"><see cref="DeleteTeamMemberRequest"/></param>
        /// <returns><see cref="DeleteTeamMemberResponse"/></returns>
        public DeleteTeamMemberResponse DeleteTeamMemberSync(DeleteTeamMemberRequest req)
        {
            return InternalRequestAsync<DeleteTeamMemberResponse>(req, "DeleteTeamMember")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a user.
        /// </summary>
        /// <param name="req"><see cref="DeleteUserRequest"/></param>
        /// <returns><see cref="DeleteUserResponse"/></returns>
        public Task<DeleteUserResponse> DeleteUser(DeleteUserRequest req)
        {
            return InternalRequestAsync<DeleteUserResponse>(req, "DeleteUser");
        }

        /// <summary>
        /// This API is used to delete a user.
        /// </summary>
        /// <param name="req"><see cref="DeleteUserRequest"/></param>
        /// <returns><see cref="DeleteUserResponse"/></returns>
        public DeleteUserResponse DeleteUserSync(DeleteUserRequest req)
        {
            return InternalRequestAsync<DeleteUserResponse>(req, "DeleteUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the time-series data for selected superapp metrics.
        /// </summary>
        /// <param name="req"><see cref="DescribeAPPDataDetailLineChartRequest"/></param>
        /// <returns><see cref="DescribeAPPDataDetailLineChartResponse"/></returns>
        public Task<DescribeAPPDataDetailLineChartResponse> DescribeAPPDataDetailLineChart(DescribeAPPDataDetailLineChartRequest req)
        {
            return InternalRequestAsync<DescribeAPPDataDetailLineChartResponse>(req, "DescribeAPPDataDetailLineChart");
        }

        /// <summary>
        /// This API is used to query the time-series data for selected superapp metrics.
        /// </summary>
        /// <param name="req"><see cref="DescribeAPPDataDetailLineChartRequest"/></param>
        /// <returns><see cref="DescribeAPPDataDetailLineChartResponse"/></returns>
        public DescribeAPPDataDetailLineChartResponse DescribeAPPDataDetailLineChartSync(DescribeAPPDataDetailLineChartRequest req)
        {
            return InternalRequestAsync<DescribeAPPDataDetailLineChartResponse>(req, "DescribeAPPDataDetailLineChart")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the data overview for the selected superapp metrics.
        /// </summary>
        /// <param name="req"><see cref="DescribeAPPDataOverviewRequest"/></param>
        /// <returns><see cref="DescribeAPPDataOverviewResponse"/></returns>
        public Task<DescribeAPPDataOverviewResponse> DescribeAPPDataOverview(DescribeAPPDataOverviewRequest req)
        {
            return InternalRequestAsync<DescribeAPPDataOverviewResponse>(req, "DescribeAPPDataOverview");
        }

        /// <summary>
        /// This API is used to query the data overview for the selected superapp metrics.
        /// </summary>
        /// <param name="req"><see cref="DescribeAPPDataOverviewRequest"/></param>
        /// <returns><see cref="DescribeAPPDataOverviewResponse"/></returns>
        public DescribeAPPDataOverviewResponse DescribeAPPDataOverviewSync(DescribeAPPDataOverviewRequest req)
        {
            return InternalRequestAsync<DescribeAPPDataOverviewResponse>(req, "DescribeAPPDataOverview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the time-series advertising data for a mini program within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeAdvertisingLineChartRequest"/></param>
        /// <returns><see cref="DescribeAdvertisingLineChartResponse"/></returns>
        public Task<DescribeAdvertisingLineChartResponse> DescribeAdvertisingLineChart(DescribeAdvertisingLineChartRequest req)
        {
            return InternalRequestAsync<DescribeAdvertisingLineChartResponse>(req, "DescribeAdvertisingLineChart");
        }

        /// <summary>
        /// This API is used to query the time-series advertising data for a mini program within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeAdvertisingLineChartRequest"/></param>
        /// <returns><see cref="DescribeAdvertisingLineChartResponse"/></returns>
        public DescribeAdvertisingLineChartResponse DescribeAdvertisingLineChartSync(DescribeAdvertisingLineChartRequest req)
        {
            return InternalRequestAsync<DescribeAdvertisingLineChartResponse>(req, "DescribeAdvertisingLineChart")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini program advertising overview.
        /// </summary>
        /// <param name="req"><see cref="DescribeAdvertisingOverviewRequest"/></param>
        /// <returns><see cref="DescribeAdvertisingOverviewResponse"/></returns>
        public Task<DescribeAdvertisingOverviewResponse> DescribeAdvertisingOverview(DescribeAdvertisingOverviewRequest req)
        {
            return InternalRequestAsync<DescribeAdvertisingOverviewResponse>(req, "DescribeAdvertisingOverview");
        }

        /// <summary>
        /// This API is used to query the mini program advertising overview.
        /// </summary>
        /// <param name="req"><see cref="DescribeAdvertisingOverviewRequest"/></param>
        /// <returns><see cref="DescribeAdvertisingOverviewResponse"/></returns>
        public DescribeAdvertisingOverviewResponse DescribeAdvertisingOverviewSync(DescribeAdvertisingOverviewRequest req)
        {
            return InternalRequestAsync<DescribeAdvertisingOverviewResponse>(req, "DescribeAdvertisingOverview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the time series data of ad metrics for a superapp within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeAppAdvertChartRequest"/></param>
        /// <returns><see cref="DescribeAppAdvertChartResponse"/></returns>
        public Task<DescribeAppAdvertChartResponse> DescribeAppAdvertChart(DescribeAppAdvertChartRequest req)
        {
            return InternalRequestAsync<DescribeAppAdvertChartResponse>(req, "DescribeAppAdvertChart");
        }

        /// <summary>
        /// This API is used to query the time series data of ad metrics for a superapp within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeAppAdvertChartRequest"/></param>
        /// <returns><see cref="DescribeAppAdvertChartResponse"/></returns>
        public DescribeAppAdvertChartResponse DescribeAppAdvertChartSync(DescribeAppAdvertChartRequest req)
        {
            return InternalRequestAsync<DescribeAppAdvertChartResponse>(req, "DescribeAppAdvertChart")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the rankings of mini programs and mini games in a superapp by the number of active devices and the number of new devices within a specified time range.
        /// </summary>
        /// <param name="req"><see cref="DescribeAppDeviceRankingRequest"/></param>
        /// <returns><see cref="DescribeAppDeviceRankingResponse"/></returns>
        public Task<DescribeAppDeviceRankingResponse> DescribeAppDeviceRanking(DescribeAppDeviceRankingRequest req)
        {
            return InternalRequestAsync<DescribeAppDeviceRankingResponse>(req, "DescribeAppDeviceRanking");
        }

        /// <summary>
        /// This API is used to query the rankings of mini programs and mini games in a superapp by the number of active devices and the number of new devices within a specified time range.
        /// </summary>
        /// <param name="req"><see cref="DescribeAppDeviceRankingRequest"/></param>
        /// <returns><see cref="DescribeAppDeviceRankingResponse"/></returns>
        public DescribeAppDeviceRankingResponse DescribeAppDeviceRankingSync(DescribeAppDeviceRankingRequest req)
        {
            return InternalRequestAsync<DescribeAppDeviceRankingResponse>(req, "DescribeAppDeviceRanking")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the daily report data of a superapp within a specified time range.
        /// </summary>
        /// <param name="req"><see cref="DescribeAppReportDetailedDataRequest"/></param>
        /// <returns><see cref="DescribeAppReportDetailedDataResponse"/></returns>
        public Task<DescribeAppReportDetailedDataResponse> DescribeAppReportDetailedData(DescribeAppReportDetailedDataRequest req)
        {
            return InternalRequestAsync<DescribeAppReportDetailedDataResponse>(req, "DescribeAppReportDetailedData");
        }

        /// <summary>
        /// This API is used to query the daily report data of a superapp within a specified time range.
        /// </summary>
        /// <param name="req"><see cref="DescribeAppReportDetailedDataRequest"/></param>
        /// <returns><see cref="DescribeAppReportDetailedDataResponse"/></returns>
        public DescribeAppReportDetailedDataResponse DescribeAppReportDetailedDataSync(DescribeAppReportDetailedDataRequest req)
        {
            return InternalRequestAsync<DescribeAppReportDetailedDataResponse>(req, "DescribeAppReportDetailedData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query overview data for a specified superapp.
        /// </summary>
        /// <param name="req"><see cref="DescribeAppReportOverviewDataRequest"/></param>
        /// <returns><see cref="DescribeAppReportOverviewDataResponse"/></returns>
        public Task<DescribeAppReportOverviewDataResponse> DescribeAppReportOverviewData(DescribeAppReportOverviewDataRequest req)
        {
            return InternalRequestAsync<DescribeAppReportOverviewDataResponse>(req, "DescribeAppReportOverviewData");
        }

        /// <summary>
        /// This API is used to query overview data for a specified superapp.
        /// </summary>
        /// <param name="req"><see cref="DescribeAppReportOverviewDataRequest"/></param>
        /// <returns><see cref="DescribeAppReportOverviewDataResponse"/></returns>
        public DescribeAppReportOverviewDataResponse DescribeAppReportOverviewDataSync(DescribeAppReportOverviewDataRequest req)
        {
            return InternalRequestAsync<DescribeAppReportOverviewDataResponse>(req, "DescribeAppReportOverviewData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the time-series data of specified metrics in the superapp overview.
        /// </summary>
        /// <param name="req"><see cref="DescribeAppReportOverviewTrendChartRequest"/></param>
        /// <returns><see cref="DescribeAppReportOverviewTrendChartResponse"/></returns>
        public Task<DescribeAppReportOverviewTrendChartResponse> DescribeAppReportOverviewTrendChart(DescribeAppReportOverviewTrendChartRequest req)
        {
            return InternalRequestAsync<DescribeAppReportOverviewTrendChartResponse>(req, "DescribeAppReportOverviewTrendChart");
        }

        /// <summary>
        /// This API is used to query the time-series data of specified metrics in the superapp overview.
        /// </summary>
        /// <param name="req"><see cref="DescribeAppReportOverviewTrendChartRequest"/></param>
        /// <returns><see cref="DescribeAppReportOverviewTrendChartResponse"/></returns>
        public DescribeAppReportOverviewTrendChartResponse DescribeAppReportOverviewTrendChartSync(DescribeAppReportOverviewTrendChartRequest req)
        {
            return InternalRequestAsync<DescribeAppReportOverviewTrendChartResponse>(req, "DescribeAppReportOverviewTrendChart")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the time-series data of a specified usage metric for a superapp within a specified time range.
        /// </summary>
        /// <param name="req"><see cref="DescribeAppUsageAnalysisTrendChartRequest"/></param>
        /// <returns><see cref="DescribeAppUsageAnalysisTrendChartResponse"/></returns>
        public Task<DescribeAppUsageAnalysisTrendChartResponse> DescribeAppUsageAnalysisTrendChart(DescribeAppUsageAnalysisTrendChartRequest req)
        {
            return InternalRequestAsync<DescribeAppUsageAnalysisTrendChartResponse>(req, "DescribeAppUsageAnalysisTrendChart");
        }

        /// <summary>
        /// This API is used to query the time-series data of a specified usage metric for a superapp within a specified time range.
        /// </summary>
        /// <param name="req"><see cref="DescribeAppUsageAnalysisTrendChartRequest"/></param>
        /// <returns><see cref="DescribeAppUsageAnalysisTrendChartResponse"/></returns>
        public DescribeAppUsageAnalysisTrendChartResponse DescribeAppUsageAnalysisTrendChartSync(DescribeAppUsageAnalysisTrendChartRequest req)
        {
            return InternalRequestAsync<DescribeAppUsageAnalysisTrendChartResponse>(req, "DescribeAppUsageAnalysisTrendChart")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the superapp details.
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationRequest"/></param>
        /// <returns><see cref="DescribeApplicationResponse"/></returns>
        public Task<DescribeApplicationResponse> DescribeApplication(DescribeApplicationRequest req)
        {
            return InternalRequestAsync<DescribeApplicationResponse>(req, "DescribeApplication");
        }

        /// <summary>
        /// This API is used to query the superapp details.
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationRequest"/></param>
        /// <returns><see cref="DescribeApplicationResponse"/></returns>
        public DescribeApplicationResponse DescribeApplicationSync(DescribeApplicationRequest req)
        {
            return InternalRequestAsync<DescribeApplicationResponse>(req, "DescribeApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the configuration files of a superapp.
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationConfigFileRequest"/></param>
        /// <returns><see cref="DescribeApplicationConfigFileResponse"/></returns>
        public Task<DescribeApplicationConfigFileResponse> DescribeApplicationConfigFile(DescribeApplicationConfigFileRequest req)
        {
            return InternalRequestAsync<DescribeApplicationConfigFileResponse>(req, "DescribeApplicationConfigFile");
        }

        /// <summary>
        /// This API is used to query the configuration files of a superapp.
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationConfigFileRequest"/></param>
        /// <returns><see cref="DescribeApplicationConfigFileResponse"/></returns>
        public DescribeApplicationConfigFileResponse DescribeApplicationConfigFileSync(DescribeApplicationConfigFileRequest req)
        {
            return InternalRequestAsync<DescribeApplicationConfigFileResponse>(req, "DescribeApplicationConfigFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the superapp configuration information.
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationConfigInfosRequest"/></param>
        /// <returns><see cref="DescribeApplicationConfigInfosResponse"/></returns>
        public Task<DescribeApplicationConfigInfosResponse> DescribeApplicationConfigInfos(DescribeApplicationConfigInfosRequest req)
        {
            return InternalRequestAsync<DescribeApplicationConfigInfosResponse>(req, "DescribeApplicationConfigInfos");
        }

        /// <summary>
        /// This API is used to query the superapp configuration information.
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationConfigInfosRequest"/></param>
        /// <returns><see cref="DescribeApplicationConfigInfosResponse"/></returns>
        public DescribeApplicationConfigInfosResponse DescribeApplicationConfigInfosSync(DescribeApplicationConfigInfosRequest req)
        {
            return InternalRequestAsync<DescribeApplicationConfigInfosResponse>(req, "DescribeApplicationConfigInfos")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query a list of superapps.
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationListRequest"/></param>
        /// <returns><see cref="DescribeApplicationListResponse"/></returns>
        public Task<DescribeApplicationListResponse> DescribeApplicationList(DescribeApplicationListRequest req)
        {
            return InternalRequestAsync<DescribeApplicationListResponse>(req, "DescribeApplicationList");
        }

        /// <summary>
        /// This API is used to query a list of superapps.
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationListRequest"/></param>
        /// <returns><see cref="DescribeApplicationListResponse"/></returns>
        public DescribeApplicationListResponse DescribeApplicationListSync(DescribeApplicationListRequest req)
        {
            return InternalRequestAsync<DescribeApplicationListResponse>(req, "DescribeApplicationList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini program or mini game list associated with a superapp.
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationMNPListRequest"/></param>
        /// <returns><see cref="DescribeApplicationMNPListResponse"/></returns>
        public Task<DescribeApplicationMNPListResponse> DescribeApplicationMNPList(DescribeApplicationMNPListRequest req)
        {
            return InternalRequestAsync<DescribeApplicationMNPListResponse>(req, "DescribeApplicationMNPList");
        }

        /// <summary>
        /// This API is used to query the mini program or mini game list associated with a superapp.
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationMNPListRequest"/></param>
        /// <returns><see cref="DescribeApplicationMNPListResponse"/></returns>
        public DescribeApplicationMNPListResponse DescribeApplicationMNPListSync(DescribeApplicationMNPListRequest req)
        {
            return InternalRequestAsync<DescribeApplicationMNPListResponse>(req, "DescribeApplicationMNPList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query a list of superapp sensitive APIs.
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationSensitiveAPIListRequest"/></param>
        /// <returns><see cref="DescribeApplicationSensitiveAPIListResponse"/></returns>
        public Task<DescribeApplicationSensitiveAPIListResponse> DescribeApplicationSensitiveAPIList(DescribeApplicationSensitiveAPIListRequest req)
        {
            return InternalRequestAsync<DescribeApplicationSensitiveAPIListResponse>(req, "DescribeApplicationSensitiveAPIList");
        }

        /// <summary>
        /// This API is used to query a list of superapp sensitive APIs.
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationSensitiveAPIListRequest"/></param>
        /// <returns><see cref="DescribeApplicationSensitiveAPIListResponse"/></returns>
        public DescribeApplicationSensitiveAPIListResponse DescribeApplicationSensitiveAPIListSync(DescribeApplicationSensitiveAPIListRequest req)
        {
            return InternalRequestAsync<DescribeApplicationSensitiveAPIListResponse>(req, "DescribeApplicationSensitiveAPIList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query usage analytics for a specified superapp within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationUsageAnalysisRequest"/></param>
        /// <returns><see cref="DescribeApplicationUsageAnalysisResponse"/></returns>
        public Task<DescribeApplicationUsageAnalysisResponse> DescribeApplicationUsageAnalysis(DescribeApplicationUsageAnalysisRequest req)
        {
            return InternalRequestAsync<DescribeApplicationUsageAnalysisResponse>(req, "DescribeApplicationUsageAnalysis");
        }

        /// <summary>
        /// This API is used to query usage analytics for a specified superapp within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationUsageAnalysisRequest"/></param>
        /// <returns><see cref="DescribeApplicationUsageAnalysisResponse"/></returns>
        public DescribeApplicationUsageAnalysisResponse DescribeApplicationUsageAnalysisSync(DescribeApplicationUsageAnalysisRequest req)
        {
            return InternalRequestAsync<DescribeApplicationUsageAnalysisResponse>(req, "DescribeApplicationUsageAnalysis")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the global domain allowlist and blocklist.
        /// </summary>
        /// <param name="req"><see cref="DescribeGlobalDomainACLRequest"/></param>
        /// <returns><see cref="DescribeGlobalDomainACLResponse"/></returns>
        public Task<DescribeGlobalDomainACLResponse> DescribeGlobalDomainACL(DescribeGlobalDomainACLRequest req)
        {
            return InternalRequestAsync<DescribeGlobalDomainACLResponse>(req, "DescribeGlobalDomainACL");
        }

        /// <summary>
        /// This API is used to query the global domain allowlist and blocklist.
        /// </summary>
        /// <param name="req"><see cref="DescribeGlobalDomainACLRequest"/></param>
        /// <returns><see cref="DescribeGlobalDomainACLResponse"/></returns>
        public DescribeGlobalDomainACLResponse DescribeGlobalDomainACLSync(DescribeGlobalDomainACLRequest req)
        {
            return InternalRequestAsync<DescribeGlobalDomainACLResponse>(req, "DescribeGlobalDomainACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the data summary for the global overview.
        /// </summary>
        /// <param name="req"><see cref="DescribeGlobalOverviewDataSummaryRequest"/></param>
        /// <returns><see cref="DescribeGlobalOverviewDataSummaryResponse"/></returns>
        public Task<DescribeGlobalOverviewDataSummaryResponse> DescribeGlobalOverviewDataSummary(DescribeGlobalOverviewDataSummaryRequest req)
        {
            return InternalRequestAsync<DescribeGlobalOverviewDataSummaryResponse>(req, "DescribeGlobalOverviewDataSummary");
        }

        /// <summary>
        /// This API is used to query the data summary for the global overview.
        /// </summary>
        /// <param name="req"><see cref="DescribeGlobalOverviewDataSummaryRequest"/></param>
        /// <returns><see cref="DescribeGlobalOverviewDataSummaryResponse"/></returns>
        public DescribeGlobalOverviewDataSummaryResponse DescribeGlobalOverviewDataSummarySync(DescribeGlobalOverviewDataSummaryRequest req)
        {
            return InternalRequestAsync<DescribeGlobalOverviewDataSummaryResponse>(req, "DescribeGlobalOverviewDataSummary")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the detailed report data for global overview within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeGlobalOverviewReportDetailRequest"/></param>
        /// <returns><see cref="DescribeGlobalOverviewReportDetailResponse"/></returns>
        public Task<DescribeGlobalOverviewReportDetailResponse> DescribeGlobalOverviewReportDetail(DescribeGlobalOverviewReportDetailRequest req)
        {
            return InternalRequestAsync<DescribeGlobalOverviewReportDetailResponse>(req, "DescribeGlobalOverviewReportDetail");
        }

        /// <summary>
        /// This API is used to query the detailed report data for global overview within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeGlobalOverviewReportDetailRequest"/></param>
        /// <returns><see cref="DescribeGlobalOverviewReportDetailResponse"/></returns>
        public DescribeGlobalOverviewReportDetailResponse DescribeGlobalOverviewReportDetailSync(DescribeGlobalOverviewReportDetailRequest req)
        {
            return InternalRequestAsync<DescribeGlobalOverviewReportDetailResponse>(req, "DescribeGlobalOverviewReportDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini game details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGRequest"/></param>
        /// <returns><see cref="DescribeMNGResponse"/></returns>
        public Task<DescribeMNGResponse> DescribeMNG(DescribeMNGRequest req)
        {
            return InternalRequestAsync<DescribeMNGResponse>(req, "DescribeMNG");
        }

        /// <summary>
        /// This API is used to query the mini game details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGRequest"/></param>
        /// <returns><see cref="DescribeMNGResponse"/></returns>
        public DescribeMNGResponse DescribeMNGSync(DescribeMNGRequest req)
        {
            return InternalRequestAsync<DescribeMNGResponse>(req, "DescribeMNG")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the detailed visit analysis data for a mini game within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAccessAnalysisDetailRequest"/></param>
        /// <returns><see cref="DescribeMNGAccessAnalysisDetailResponse"/></returns>
        public Task<DescribeMNGAccessAnalysisDetailResponse> DescribeMNGAccessAnalysisDetail(DescribeMNGAccessAnalysisDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNGAccessAnalysisDetailResponse>(req, "DescribeMNGAccessAnalysisDetail");
        }

        /// <summary>
        /// This API is used to query the detailed visit analysis data for a mini game within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAccessAnalysisDetailRequest"/></param>
        /// <returns><see cref="DescribeMNGAccessAnalysisDetailResponse"/></returns>
        public DescribeMNGAccessAnalysisDetailResponse DescribeMNGAccessAnalysisDetailSync(DescribeMNGAccessAnalysisDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNGAccessAnalysisDetailResponse>(req, "DescribeMNGAccessAnalysisDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the time-series visit data of a mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAccessAnalysisLineChartRequest"/></param>
        /// <returns><see cref="DescribeMNGAccessAnalysisLineChartResponse"/></returns>
        public Task<DescribeMNGAccessAnalysisLineChartResponse> DescribeMNGAccessAnalysisLineChart(DescribeMNGAccessAnalysisLineChartRequest req)
        {
            return InternalRequestAsync<DescribeMNGAccessAnalysisLineChartResponse>(req, "DescribeMNGAccessAnalysisLineChart");
        }

        /// <summary>
        /// This API is used to query the time-series visit data of a mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAccessAnalysisLineChartRequest"/></param>
        /// <returns><see cref="DescribeMNGAccessAnalysisLineChartResponse"/></returns>
        public DescribeMNGAccessAnalysisLineChartResponse DescribeMNGAccessAnalysisLineChartSync(DescribeMNGAccessAnalysisLineChartRequest req)
        {
            return InternalRequestAsync<DescribeMNGAccessAnalysisLineChartResponse>(req, "DescribeMNGAccessAnalysisLineChart")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query an overview of visit analysis data for a mini game within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAccessAnalysisOverviewRequest"/></param>
        /// <returns><see cref="DescribeMNGAccessAnalysisOverviewResponse"/></returns>
        public Task<DescribeMNGAccessAnalysisOverviewResponse> DescribeMNGAccessAnalysisOverview(DescribeMNGAccessAnalysisOverviewRequest req)
        {
            return InternalRequestAsync<DescribeMNGAccessAnalysisOverviewResponse>(req, "DescribeMNGAccessAnalysisOverview");
        }

        /// <summary>
        /// This API is used to query an overview of visit analysis data for a mini game within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAccessAnalysisOverviewRequest"/></param>
        /// <returns><see cref="DescribeMNGAccessAnalysisOverviewResponse"/></returns>
        public DescribeMNGAccessAnalysisOverviewResponse DescribeMNGAccessAnalysisOverviewSync(DescribeMNGAccessAnalysisOverviewRequest req)
        {
            return InternalRequestAsync<DescribeMNGAccessAnalysisOverviewResponse>(req, "DescribeMNGAccessAnalysisOverview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini game real-time active user statistics.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGActiveUserRealTimeStatisticsRequest"/></param>
        /// <returns><see cref="DescribeMNGActiveUserRealTimeStatisticsResponse"/></returns>
        public Task<DescribeMNGActiveUserRealTimeStatisticsResponse> DescribeMNGActiveUserRealTimeStatistics(DescribeMNGActiveUserRealTimeStatisticsRequest req)
        {
            return InternalRequestAsync<DescribeMNGActiveUserRealTimeStatisticsResponse>(req, "DescribeMNGActiveUserRealTimeStatistics");
        }

        /// <summary>
        /// This API is used to query the mini game real-time active user statistics.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGActiveUserRealTimeStatisticsRequest"/></param>
        /// <returns><see cref="DescribeMNGActiveUserRealTimeStatisticsResponse"/></returns>
        public DescribeMNGActiveUserRealTimeStatisticsResponse DescribeMNGActiveUserRealTimeStatisticsSync(DescribeMNGActiveUserRealTimeStatisticsRequest req)
        {
            return InternalRequestAsync<DescribeMNGActiveUserRealTimeStatisticsResponse>(req, "DescribeMNGActiveUserRealTimeStatistics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the detailed mini game advertising data over a specified period.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAdvertisingDetailRequest"/></param>
        /// <returns><see cref="DescribeMNGAdvertisingDetailResponse"/></returns>
        public Task<DescribeMNGAdvertisingDetailResponse> DescribeMNGAdvertisingDetail(DescribeMNGAdvertisingDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNGAdvertisingDetailResponse>(req, "DescribeMNGAdvertisingDetail");
        }

        /// <summary>
        /// This API is used to query the detailed mini game advertising data over a specified period.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAdvertisingDetailRequest"/></param>
        /// <returns><see cref="DescribeMNGAdvertisingDetailResponse"/></returns>
        public DescribeMNGAdvertisingDetailResponse DescribeMNGAdvertisingDetailSync(DescribeMNGAdvertisingDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNGAdvertisingDetailResponse>(req, "DescribeMNGAdvertisingDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the time-series advertising data of a mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAdvertisingLineChartRequest"/></param>
        /// <returns><see cref="DescribeMNGAdvertisingLineChartResponse"/></returns>
        public Task<DescribeMNGAdvertisingLineChartResponse> DescribeMNGAdvertisingLineChart(DescribeMNGAdvertisingLineChartRequest req)
        {
            return InternalRequestAsync<DescribeMNGAdvertisingLineChartResponse>(req, "DescribeMNGAdvertisingLineChart");
        }

        /// <summary>
        /// This API is used to query the time-series advertising data of a mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAdvertisingLineChartRequest"/></param>
        /// <returns><see cref="DescribeMNGAdvertisingLineChartResponse"/></returns>
        public DescribeMNGAdvertisingLineChartResponse DescribeMNGAdvertisingLineChartSync(DescribeMNGAdvertisingLineChartRequest req)
        {
            return InternalRequestAsync<DescribeMNGAdvertisingLineChartResponse>(req, "DescribeMNGAdvertisingLineChart")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query an overview of mini game ad metrics within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAdvertisingOverviewRequest"/></param>
        /// <returns><see cref="DescribeMNGAdvertisingOverviewResponse"/></returns>
        public Task<DescribeMNGAdvertisingOverviewResponse> DescribeMNGAdvertisingOverview(DescribeMNGAdvertisingOverviewRequest req)
        {
            return InternalRequestAsync<DescribeMNGAdvertisingOverviewResponse>(req, "DescribeMNGAdvertisingOverview");
        }

        /// <summary>
        /// This API is used to query an overview of mini game ad metrics within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAdvertisingOverviewRequest"/></param>
        /// <returns><see cref="DescribeMNGAdvertisingOverviewResponse"/></returns>
        public DescribeMNGAdvertisingOverviewResponse DescribeMNGAdvertisingOverviewSync(DescribeMNGAdvertisingOverviewRequest req)
        {
            return InternalRequestAsync<DescribeMNGAdvertisingOverviewResponse>(req, "DescribeMNGAdvertisingOverview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query mini game version information across all phases.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAllStageVersionsRequest"/></param>
        /// <returns><see cref="DescribeMNGAllStageVersionsResponse"/></returns>
        public Task<DescribeMNGAllStageVersionsResponse> DescribeMNGAllStageVersions(DescribeMNGAllStageVersionsRequest req)
        {
            return InternalRequestAsync<DescribeMNGAllStageVersionsResponse>(req, "DescribeMNGAllStageVersions");
        }

        /// <summary>
        /// This API is used to query mini game version information across all phases.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAllStageVersionsRequest"/></param>
        /// <returns><see cref="DescribeMNGAllStageVersionsResponse"/></returns>
        public DescribeMNGAllStageVersionsResponse DescribeMNGAllStageVersionsSync(DescribeMNGAllStageVersionsRequest req)
        {
            return InternalRequestAsync<DescribeMNGAllStageVersionsResponse>(req, "DescribeMNGAllStageVersions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query mini game secret keys.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAppSecretRequest"/></param>
        /// <returns><see cref="DescribeMNGAppSecretResponse"/></returns>
        public Task<DescribeMNGAppSecretResponse> DescribeMNGAppSecret(DescribeMNGAppSecretRequest req)
        {
            return InternalRequestAsync<DescribeMNGAppSecretResponse>(req, "DescribeMNGAppSecret");
        }

        /// <summary>
        /// This API is used to query mini game secret keys.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGAppSecretRequest"/></param>
        /// <returns><see cref="DescribeMNGAppSecretResponse"/></returns>
        public DescribeMNGAppSecretResponse DescribeMNGAppSecretSync(DescribeMNGAppSecretRequest req)
        {
            return InternalRequestAsync<DescribeMNGAppSecretResponse>(req, "DescribeMNGAppSecret")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini game categories.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGCategoryRequest"/></param>
        /// <returns><see cref="DescribeMNGCategoryResponse"/></returns>
        public Task<DescribeMNGCategoryResponse> DescribeMNGCategory(DescribeMNGCategoryRequest req)
        {
            return InternalRequestAsync<DescribeMNGCategoryResponse>(req, "DescribeMNGCategory");
        }

        /// <summary>
        /// This API is used to query the mini game categories.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGCategoryRequest"/></param>
        /// <returns><see cref="DescribeMNGCategoryResponse"/></returns>
        public DescribeMNGCategoryResponse DescribeMNGCategorySync(DescribeMNGCategoryRequest req)
        {
            return InternalRequestAsync<DescribeMNGCategoryResponse>(req, "DescribeMNGCategory")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the domain name allowlist/blocklist of a mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGDomainACLRequest"/></param>
        /// <returns><see cref="DescribeMNGDomainACLResponse"/></returns>
        public Task<DescribeMNGDomainACLResponse> DescribeMNGDomainACL(DescribeMNGDomainACLRequest req)
        {
            return InternalRequestAsync<DescribeMNGDomainACLResponse>(req, "DescribeMNGDomainACL");
        }

        /// <summary>
        /// This API is used to query the domain name allowlist/blocklist of a mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGDomainACLRequest"/></param>
        /// <returns><see cref="DescribeMNGDomainACLResponse"/></returns>
        public DescribeMNGDomainACLResponse DescribeMNGDomainACLSync(DescribeMNGDomainACLRequest req)
        {
            return InternalRequestAsync<DescribeMNGDomainACLResponse>(req, "DescribeMNGDomainACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of mini games.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGListRequest"/></param>
        /// <returns><see cref="DescribeMNGListResponse"/></returns>
        public Task<DescribeMNGListResponse> DescribeMNGList(DescribeMNGListRequest req)
        {
            return InternalRequestAsync<DescribeMNGListResponse>(req, "DescribeMNGList");
        }

        /// <summary>
        /// This API is used to query the list of mini games.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGListRequest"/></param>
        /// <returns><see cref="DescribeMNGListResponse"/></returns>
        public DescribeMNGListResponse DescribeMNGListSync(DescribeMNGListRequest req)
        {
            return InternalRequestAsync<DescribeMNGListResponse>(req, "DescribeMNGList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the detailed mini game monthly active user data.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGMAUDataDetailRequest"/></param>
        /// <returns><see cref="DescribeMNGMAUDataDetailResponse"/></returns>
        public Task<DescribeMNGMAUDataDetailResponse> DescribeMNGMAUDataDetail(DescribeMNGMAUDataDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNGMAUDataDetailResponse>(req, "DescribeMNGMAUDataDetail");
        }

        /// <summary>
        /// This API is used to query the detailed mini game monthly active user data.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGMAUDataDetailRequest"/></param>
        /// <returns><see cref="DescribeMNGMAUDataDetailResponse"/></returns>
        public DescribeMNGMAUDataDetailResponse DescribeMNGMAUDataDetailSync(DescribeMNGMAUDataDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNGMAUDataDetailResponse>(req, "DescribeMNGMAUDataDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the time-series MAU data of a mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGMAULineChartRequest"/></param>
        /// <returns><see cref="DescribeMNGMAULineChartResponse"/></returns>
        public Task<DescribeMNGMAULineChartResponse> DescribeMNGMAULineChart(DescribeMNGMAULineChartRequest req)
        {
            return InternalRequestAsync<DescribeMNGMAULineChartResponse>(req, "DescribeMNGMAULineChart");
        }

        /// <summary>
        /// This API is used to query the time-series MAU data of a mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGMAULineChartRequest"/></param>
        /// <returns><see cref="DescribeMNGMAULineChartResponse"/></returns>
        public DescribeMNGMAULineChartResponse DescribeMNGMAULineChartSync(DescribeMNGMAULineChartRequest req)
        {
            return InternalRequestAsync<DescribeMNGMAULineChartResponse>(req, "DescribeMNGMAULineChart")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the MAU comparison data for a mini game between two months.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGMAUMonthlyComparisonMetricCardRequest"/></param>
        /// <returns><see cref="DescribeMNGMAUMonthlyComparisonMetricCardResponse"/></returns>
        public Task<DescribeMNGMAUMonthlyComparisonMetricCardResponse> DescribeMNGMAUMonthlyComparisonMetricCard(DescribeMNGMAUMonthlyComparisonMetricCardRequest req)
        {
            return InternalRequestAsync<DescribeMNGMAUMonthlyComparisonMetricCardResponse>(req, "DescribeMNGMAUMonthlyComparisonMetricCard");
        }

        /// <summary>
        /// This API is used to query the MAU comparison data for a mini game between two months.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGMAUMonthlyComparisonMetricCardRequest"/></param>
        /// <returns><see cref="DescribeMNGMAUMonthlyComparisonMetricCardResponse"/></returns>
        public DescribeMNGMAUMonthlyComparisonMetricCardResponse DescribeMNGMAUMonthlyComparisonMetricCardSync(DescribeMNGMAUMonthlyComparisonMetricCardRequest req)
        {
            return InternalRequestAsync<DescribeMNGMAUMonthlyComparisonMetricCardResponse>(req, "DescribeMNGMAUMonthlyComparisonMetricCard")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the download URL of the mini game package.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGOfflinePackageURLRequest"/></param>
        /// <returns><see cref="DescribeMNGOfflinePackageURLResponse"/></returns>
        public Task<DescribeMNGOfflinePackageURLResponse> DescribeMNGOfflinePackageURL(DescribeMNGOfflinePackageURLRequest req)
        {
            return InternalRequestAsync<DescribeMNGOfflinePackageURLResponse>(req, "DescribeMNGOfflinePackageURL");
        }

        /// <summary>
        /// This API is used to query the download URL of the mini game package.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGOfflinePackageURLRequest"/></param>
        /// <returns><see cref="DescribeMNGOfflinePackageURLResponse"/></returns>
        public DescribeMNGOfflinePackageURLResponse DescribeMNGOfflinePackageURLSync(DescribeMNGOfflinePackageURLRequest req)
        {
            return InternalRequestAsync<DescribeMNGOfflinePackageURLResponse>(req, "DescribeMNGOfflinePackageURL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the time-series payment data of a mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGPaymentLineChartRequest"/></param>
        /// <returns><see cref="DescribeMNGPaymentLineChartResponse"/></returns>
        public Task<DescribeMNGPaymentLineChartResponse> DescribeMNGPaymentLineChart(DescribeMNGPaymentLineChartRequest req)
        {
            return InternalRequestAsync<DescribeMNGPaymentLineChartResponse>(req, "DescribeMNGPaymentLineChart");
        }

        /// <summary>
        /// This API is used to query the time-series payment data of a mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGPaymentLineChartRequest"/></param>
        /// <returns><see cref="DescribeMNGPaymentLineChartResponse"/></returns>
        public DescribeMNGPaymentLineChartResponse DescribeMNGPaymentLineChartSync(DescribeMNGPaymentLineChartRequest req)
        {
            return InternalRequestAsync<DescribeMNGPaymentLineChartResponse>(req, "DescribeMNGPaymentLineChart")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query an overview of mini game payment data within a specified period.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGPaymentOverviewRequest"/></param>
        /// <returns><see cref="DescribeMNGPaymentOverviewResponse"/></returns>
        public Task<DescribeMNGPaymentOverviewResponse> DescribeMNGPaymentOverview(DescribeMNGPaymentOverviewRequest req)
        {
            return InternalRequestAsync<DescribeMNGPaymentOverviewResponse>(req, "DescribeMNGPaymentOverview");
        }

        /// <summary>
        /// This API is used to query an overview of mini game payment data within a specified period.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGPaymentOverviewRequest"/></param>
        /// <returns><see cref="DescribeMNGPaymentOverviewResponse"/></returns>
        public DescribeMNGPaymentOverviewResponse DescribeMNGPaymentOverviewSync(DescribeMNGPaymentOverviewRequest req)
        {
            return InternalRequestAsync<DescribeMNGPaymentOverviewResponse>(req, "DescribeMNGPaymentOverview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query a detailed payment report data for a mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGPaymentReportDetailRequest"/></param>
        /// <returns><see cref="DescribeMNGPaymentReportDetailResponse"/></returns>
        public Task<DescribeMNGPaymentReportDetailResponse> DescribeMNGPaymentReportDetail(DescribeMNGPaymentReportDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNGPaymentReportDetailResponse>(req, "DescribeMNGPaymentReportDetail");
        }

        /// <summary>
        /// This API is used to query a detailed payment report data for a mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGPaymentReportDetailRequest"/></param>
        /// <returns><see cref="DescribeMNGPaymentReportDetailResponse"/></returns>
        public DescribeMNGPaymentReportDetailResponse DescribeMNGPaymentReportDetailSync(DescribeMNGPaymentReportDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNGPaymentReportDetailResponse>(req, "DescribeMNGPaymentReportDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini game payment retention data.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGPaymentRetentionAnalysisRequest"/></param>
        /// <returns><see cref="DescribeMNGPaymentRetentionAnalysisResponse"/></returns>
        public Task<DescribeMNGPaymentRetentionAnalysisResponse> DescribeMNGPaymentRetentionAnalysis(DescribeMNGPaymentRetentionAnalysisRequest req)
        {
            return InternalRequestAsync<DescribeMNGPaymentRetentionAnalysisResponse>(req, "DescribeMNGPaymentRetentionAnalysis");
        }

        /// <summary>
        /// This API is used to query the mini game payment retention data.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGPaymentRetentionAnalysisRequest"/></param>
        /// <returns><see cref="DescribeMNGPaymentRetentionAnalysisResponse"/></returns>
        public DescribeMNGPaymentRetentionAnalysisResponse DescribeMNGPaymentRetentionAnalysisSync(DescribeMNGPaymentRetentionAnalysisRequest req)
        {
            return InternalRequestAsync<DescribeMNGPaymentRetentionAnalysisResponse>(req, "DescribeMNGPaymentRetentionAnalysis")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini game preview details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGPreviewRequest"/></param>
        /// <returns><see cref="DescribeMNGPreviewResponse"/></returns>
        public Task<DescribeMNGPreviewResponse> DescribeMNGPreview(DescribeMNGPreviewRequest req)
        {
            return InternalRequestAsync<DescribeMNGPreviewResponse>(req, "DescribeMNGPreview");
        }

        /// <summary>
        /// This API is used to query the mini game preview details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGPreviewRequest"/></param>
        /// <returns><see cref="DescribeMNGPreviewResponse"/></returns>
        public DescribeMNGPreviewResponse DescribeMNGPreviewSync(DescribeMNGPreviewRequest req)
        {
            return InternalRequestAsync<DescribeMNGPreviewResponse>(req, "DescribeMNGPreview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the release version history of a mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGReleasedVersionHistoryRequest"/></param>
        /// <returns><see cref="DescribeMNGReleasedVersionHistoryResponse"/></returns>
        public Task<DescribeMNGReleasedVersionHistoryResponse> DescribeMNGReleasedVersionHistory(DescribeMNGReleasedVersionHistoryRequest req)
        {
            return InternalRequestAsync<DescribeMNGReleasedVersionHistoryResponse>(req, "DescribeMNGReleasedVersionHistory");
        }

        /// <summary>
        /// This API is used to query the release version history of a mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGReleasedVersionHistoryRequest"/></param>
        /// <returns><see cref="DescribeMNGReleasedVersionHistoryResponse"/></returns>
        public DescribeMNGReleasedVersionHistoryResponse DescribeMNGReleasedVersionHistorySync(DescribeMNGReleasedVersionHistoryRequest req)
        {
            return InternalRequestAsync<DescribeMNGReleasedVersionHistoryResponse>(req, "DescribeMNGReleasedVersionHistory")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the user retention data for a mini game within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGRetentionDataRequest"/></param>
        /// <returns><see cref="DescribeMNGRetentionDataResponse"/></returns>
        public Task<DescribeMNGRetentionDataResponse> DescribeMNGRetentionData(DescribeMNGRetentionDataRequest req)
        {
            return InternalRequestAsync<DescribeMNGRetentionDataResponse>(req, "DescribeMNGRetentionData");
        }

        /// <summary>
        /// This API is used to query the user retention data for a mini game within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGRetentionDataRequest"/></param>
        /// <returns><see cref="DescribeMNGRetentionDataResponse"/></returns>
        public DescribeMNGRetentionDataResponse DescribeMNGRetentionDataSync(DescribeMNGRetentionDataRequest req)
        {
            return InternalRequestAsync<DescribeMNGRetentionDataResponse>(req, "DescribeMNGRetentionData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the details of permission requests to allow a mini game to call sensitive APIs.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGSensitiveAPIPermissionApprovalRequest"/></param>
        /// <returns><see cref="DescribeMNGSensitiveAPIPermissionApprovalResponse"/></returns>
        public Task<DescribeMNGSensitiveAPIPermissionApprovalResponse> DescribeMNGSensitiveAPIPermissionApproval(DescribeMNGSensitiveAPIPermissionApprovalRequest req)
        {
            return InternalRequestAsync<DescribeMNGSensitiveAPIPermissionApprovalResponse>(req, "DescribeMNGSensitiveAPIPermissionApproval");
        }

        /// <summary>
        /// This API is used to query the details of permission requests to allow a mini game to call sensitive APIs.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGSensitiveAPIPermissionApprovalRequest"/></param>
        /// <returns><see cref="DescribeMNGSensitiveAPIPermissionApprovalResponse"/></returns>
        public DescribeMNGSensitiveAPIPermissionApprovalResponse DescribeMNGSensitiveAPIPermissionApprovalSync(DescribeMNGSensitiveAPIPermissionApprovalRequest req)
        {
            return InternalRequestAsync<DescribeMNGSensitiveAPIPermissionApprovalResponse>(req, "DescribeMNGSensitiveAPIPermissionApproval")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query a list of sensitive APIs that are available to the mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGSensitiveAPIPermissionListRequest"/></param>
        /// <returns><see cref="DescribeMNGSensitiveAPIPermissionListResponse"/></returns>
        public Task<DescribeMNGSensitiveAPIPermissionListResponse> DescribeMNGSensitiveAPIPermissionList(DescribeMNGSensitiveAPIPermissionListRequest req)
        {
            return InternalRequestAsync<DescribeMNGSensitiveAPIPermissionListResponse>(req, "DescribeMNGSensitiveAPIPermissionList");
        }

        /// <summary>
        /// This API is used to query a list of sensitive APIs that are available to the mini game.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGSensitiveAPIPermissionListRequest"/></param>
        /// <returns><see cref="DescribeMNGSensitiveAPIPermissionListResponse"/></returns>
        public DescribeMNGSensitiveAPIPermissionListResponse DescribeMNGSensitiveAPIPermissionListSync(DescribeMNGSensitiveAPIPermissionListRequest req)
        {
            return InternalRequestAsync<DescribeMNGSensitiveAPIPermissionListResponse>(req, "DescribeMNGSensitiveAPIPermissionList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query mini game subscription message template details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGSubscribeMessageTemplateRequest"/></param>
        /// <returns><see cref="DescribeMNGSubscribeMessageTemplateResponse"/></returns>
        public Task<DescribeMNGSubscribeMessageTemplateResponse> DescribeMNGSubscribeMessageTemplate(DescribeMNGSubscribeMessageTemplateRequest req)
        {
            return InternalRequestAsync<DescribeMNGSubscribeMessageTemplateResponse>(req, "DescribeMNGSubscribeMessageTemplate");
        }

        /// <summary>
        /// This API is used to query mini game subscription message template details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGSubscribeMessageTemplateRequest"/></param>
        /// <returns><see cref="DescribeMNGSubscribeMessageTemplateResponse"/></returns>
        public DescribeMNGSubscribeMessageTemplateResponse DescribeMNGSubscribeMessageTemplateSync(DescribeMNGSubscribeMessageTemplateRequest req)
        {
            return InternalRequestAsync<DescribeMNGSubscribeMessageTemplateResponse>(req, "DescribeMNGSubscribeMessageTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query mini game subscription message template library details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGSubscribeMessageTemplateLibraryRequest"/></param>
        /// <returns><see cref="DescribeMNGSubscribeMessageTemplateLibraryResponse"/></returns>
        public Task<DescribeMNGSubscribeMessageTemplateLibraryResponse> DescribeMNGSubscribeMessageTemplateLibrary(DescribeMNGSubscribeMessageTemplateLibraryRequest req)
        {
            return InternalRequestAsync<DescribeMNGSubscribeMessageTemplateLibraryResponse>(req, "DescribeMNGSubscribeMessageTemplateLibrary");
        }

        /// <summary>
        /// This API is used to query mini game subscription message template library details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGSubscribeMessageTemplateLibraryRequest"/></param>
        /// <returns><see cref="DescribeMNGSubscribeMessageTemplateLibraryResponse"/></returns>
        public DescribeMNGSubscribeMessageTemplateLibraryResponse DescribeMNGSubscribeMessageTemplateLibrarySync(DescribeMNGSubscribeMessageTemplateLibraryRequest req)
        {
            return InternalRequestAsync<DescribeMNGSubscribeMessageTemplateLibraryResponse>(req, "DescribeMNGSubscribeMessageTemplateLibrary")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini game subscription message template library list.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGSubscribeMessageTemplateLibraryListRequest"/></param>
        /// <returns><see cref="DescribeMNGSubscribeMessageTemplateLibraryListResponse"/></returns>
        public Task<DescribeMNGSubscribeMessageTemplateLibraryListResponse> DescribeMNGSubscribeMessageTemplateLibraryList(DescribeMNGSubscribeMessageTemplateLibraryListRequest req)
        {
            return InternalRequestAsync<DescribeMNGSubscribeMessageTemplateLibraryListResponse>(req, "DescribeMNGSubscribeMessageTemplateLibraryList");
        }

        /// <summary>
        /// This API is used to query the mini game subscription message template library list.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGSubscribeMessageTemplateLibraryListRequest"/></param>
        /// <returns><see cref="DescribeMNGSubscribeMessageTemplateLibraryListResponse"/></returns>
        public DescribeMNGSubscribeMessageTemplateLibraryListResponse DescribeMNGSubscribeMessageTemplateLibraryListSync(DescribeMNGSubscribeMessageTemplateLibraryListRequest req)
        {
            return InternalRequestAsync<DescribeMNGSubscribeMessageTemplateLibraryListResponse>(req, "DescribeMNGSubscribeMessageTemplateLibraryList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini game subscription message template list.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGSubscribeMessageTemplateListRequest"/></param>
        /// <returns><see cref="DescribeMNGSubscribeMessageTemplateListResponse"/></returns>
        public Task<DescribeMNGSubscribeMessageTemplateListResponse> DescribeMNGSubscribeMessageTemplateList(DescribeMNGSubscribeMessageTemplateListRequest req)
        {
            return InternalRequestAsync<DescribeMNGSubscribeMessageTemplateListResponse>(req, "DescribeMNGSubscribeMessageTemplateList");
        }

        /// <summary>
        /// This API is used to query the mini game subscription message template list.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGSubscribeMessageTemplateListRequest"/></param>
        /// <returns><see cref="DescribeMNGSubscribeMessageTemplateListResponse"/></returns>
        public DescribeMNGSubscribeMessageTemplateListResponse DescribeMNGSubscribeMessageTemplateListSync(DescribeMNGSubscribeMessageTemplateListRequest req)
        {
            return InternalRequestAsync<DescribeMNGSubscribeMessageTemplateListResponse>(req, "DescribeMNGSubscribeMessageTemplateList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini game version creation results.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGVersionRequest"/></param>
        /// <returns><see cref="DescribeMNGVersionResponse"/></returns>
        public Task<DescribeMNGVersionResponse> DescribeMNGVersion(DescribeMNGVersionRequest req)
        {
            return InternalRequestAsync<DescribeMNGVersionResponse>(req, "DescribeMNGVersion");
        }

        /// <summary>
        /// This API is used to query the mini game version creation results.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGVersionRequest"/></param>
        /// <returns><see cref="DescribeMNGVersionResponse"/></returns>
        public DescribeMNGVersionResponse DescribeMNGVersionSync(DescribeMNGVersionRequest req)
        {
            return InternalRequestAsync<DescribeMNGVersionResponse>(req, "DescribeMNGVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query mini game version approval details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGVersionAuditDetailRequest"/></param>
        /// <returns><see cref="DescribeMNGVersionAuditDetailResponse"/></returns>
        public Task<DescribeMNGVersionAuditDetailResponse> DescribeMNGVersionAuditDetail(DescribeMNGVersionAuditDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNGVersionAuditDetailResponse>(req, "DescribeMNGVersionAuditDetail");
        }

        /// <summary>
        /// This API is used to query mini game version approval details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGVersionAuditDetailRequest"/></param>
        /// <returns><see cref="DescribeMNGVersionAuditDetailResponse"/></returns>
        public DescribeMNGVersionAuditDetailResponse DescribeMNGVersionAuditDetailSync(DescribeMNGVersionAuditDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNGVersionAuditDetailResponse>(req, "DescribeMNGVersionAuditDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query mini game version approval records.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGVersionAuditListRequest"/></param>
        /// <returns><see cref="DescribeMNGVersionAuditListResponse"/></returns>
        public Task<DescribeMNGVersionAuditListResponse> DescribeMNGVersionAuditList(DescribeMNGVersionAuditListRequest req)
        {
            return InternalRequestAsync<DescribeMNGVersionAuditListResponse>(req, "DescribeMNGVersionAuditList");
        }

        /// <summary>
        /// This API is used to query mini game version approval records.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNGVersionAuditListRequest"/></param>
        /// <returns><see cref="DescribeMNGVersionAuditListResponse"/></returns>
        public DescribeMNGVersionAuditListResponse DescribeMNGVersionAuditListSync(DescribeMNGVersionAuditListRequest req)
        {
            return InternalRequestAsync<DescribeMNGVersionAuditListResponse>(req, "DescribeMNGVersionAuditList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini program details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPRequest"/></param>
        /// <returns><see cref="DescribeMNPResponse"/></returns>
        public Task<DescribeMNPResponse> DescribeMNP(DescribeMNPRequest req)
        {
            return InternalRequestAsync<DescribeMNPResponse>(req, "DescribeMNP");
        }

        /// <summary>
        /// This API is used to query the mini program details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPRequest"/></param>
        /// <returns><see cref="DescribeMNPResponse"/></returns>
        public DescribeMNPResponse DescribeMNPSync(DescribeMNPRequest req)
        {
            return InternalRequestAsync<DescribeMNPResponse>(req, "DescribeMNP")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the overview of mini program visit analysis data within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPAccessAnalysisOverviewRequest"/></param>
        /// <returns><see cref="DescribeMNPAccessAnalysisOverviewResponse"/></returns>
        public Task<DescribeMNPAccessAnalysisOverviewResponse> DescribeMNPAccessAnalysisOverview(DescribeMNPAccessAnalysisOverviewRequest req)
        {
            return InternalRequestAsync<DescribeMNPAccessAnalysisOverviewResponse>(req, "DescribeMNPAccessAnalysisOverview");
        }

        /// <summary>
        /// This API is used to query the overview of mini program visit analysis data within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPAccessAnalysisOverviewRequest"/></param>
        /// <returns><see cref="DescribeMNPAccessAnalysisOverviewResponse"/></returns>
        public DescribeMNPAccessAnalysisOverviewResponse DescribeMNPAccessAnalysisOverviewSync(DescribeMNPAccessAnalysisOverviewRequest req)
        {
            return InternalRequestAsync<DescribeMNPAccessAnalysisOverviewResponse>(req, "DescribeMNPAccessAnalysisOverview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini program real-time active user statistics.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPActiveUserRealTimeStatisticsRequest"/></param>
        /// <returns><see cref="DescribeMNPActiveUserRealTimeStatisticsResponse"/></returns>
        public Task<DescribeMNPActiveUserRealTimeStatisticsResponse> DescribeMNPActiveUserRealTimeStatistics(DescribeMNPActiveUserRealTimeStatisticsRequest req)
        {
            return InternalRequestAsync<DescribeMNPActiveUserRealTimeStatisticsResponse>(req, "DescribeMNPActiveUserRealTimeStatistics");
        }

        /// <summary>
        /// This API is used to query the mini program real-time active user statistics.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPActiveUserRealTimeStatisticsRequest"/></param>
        /// <returns><see cref="DescribeMNPActiveUserRealTimeStatisticsResponse"/></returns>
        public DescribeMNPActiveUserRealTimeStatisticsResponse DescribeMNPActiveUserRealTimeStatisticsSync(DescribeMNPActiveUserRealTimeStatisticsRequest req)
        {
            return InternalRequestAsync<DescribeMNPActiveUserRealTimeStatisticsResponse>(req, "DescribeMNPActiveUserRealTimeStatistics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the detailed advertising data for a mini program within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPAdvertisingDetailRequest"/></param>
        /// <returns><see cref="DescribeMNPAdvertisingDetailResponse"/></returns>
        public Task<DescribeMNPAdvertisingDetailResponse> DescribeMNPAdvertisingDetail(DescribeMNPAdvertisingDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNPAdvertisingDetailResponse>(req, "DescribeMNPAdvertisingDetail");
        }

        /// <summary>
        /// This API is used to query the detailed advertising data for a mini program within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPAdvertisingDetailRequest"/></param>
        /// <returns><see cref="DescribeMNPAdvertisingDetailResponse"/></returns>
        public DescribeMNPAdvertisingDetailResponse DescribeMNPAdvertisingDetailSync(DescribeMNPAdvertisingDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNPAdvertisingDetailResponse>(req, "DescribeMNPAdvertisingDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query mini program version information across all phases.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPAllStageVersionsRequest"/></param>
        /// <returns><see cref="DescribeMNPAllStageVersionsResponse"/></returns>
        public Task<DescribeMNPAllStageVersionsResponse> DescribeMNPAllStageVersions(DescribeMNPAllStageVersionsRequest req)
        {
            return InternalRequestAsync<DescribeMNPAllStageVersionsResponse>(req, "DescribeMNPAllStageVersions");
        }

        /// <summary>
        /// This API is used to query mini program version information across all phases.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPAllStageVersionsRequest"/></param>
        /// <returns><see cref="DescribeMNPAllStageVersionsResponse"/></returns>
        public DescribeMNPAllStageVersionsResponse DescribeMNPAllStageVersionsSync(DescribeMNPAllStageVersionsRequest req)
        {
            return InternalRequestAsync<DescribeMNPAllStageVersionsResponse>(req, "DescribeMNPAllStageVersions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query mini program secret keys.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPAppSecretRequest"/></param>
        /// <returns><see cref="DescribeMNPAppSecretResponse"/></returns>
        public Task<DescribeMNPAppSecretResponse> DescribeMNPAppSecret(DescribeMNPAppSecretRequest req)
        {
            return InternalRequestAsync<DescribeMNPAppSecretResponse>(req, "DescribeMNPAppSecret");
        }

        /// <summary>
        /// This API is used to query mini program secret keys.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPAppSecretRequest"/></param>
        /// <returns><see cref="DescribeMNPAppSecretResponse"/></returns>
        public DescribeMNPAppSecretResponse DescribeMNPAppSecretSync(DescribeMNPAppSecretRequest req)
        {
            return InternalRequestAsync<DescribeMNPAppSecretResponse>(req, "DescribeMNPAppSecret")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query a list of approval requests related with a mini program.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPApprovalListRequest"/></param>
        /// <returns><see cref="DescribeMNPApprovalListResponse"/></returns>
        public Task<DescribeMNPApprovalListResponse> DescribeMNPApprovalList(DescribeMNPApprovalListRequest req)
        {
            return InternalRequestAsync<DescribeMNPApprovalListResponse>(req, "DescribeMNPApprovalList");
        }

        /// <summary>
        /// This API is used to query a list of approval requests related with a mini program.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPApprovalListRequest"/></param>
        /// <returns><see cref="DescribeMNPApprovalListResponse"/></returns>
        public DescribeMNPApprovalListResponse DescribeMNPApprovalListSync(DescribeMNPApprovalListRequest req)
        {
            return InternalRequestAsync<DescribeMNPApprovalListResponse>(req, "DescribeMNPApprovalList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini program category list.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPCategoryRequest"/></param>
        /// <returns><see cref="DescribeMNPCategoryResponse"/></returns>
        public Task<DescribeMNPCategoryResponse> DescribeMNPCategory(DescribeMNPCategoryRequest req)
        {
            return InternalRequestAsync<DescribeMNPCategoryResponse>(req, "DescribeMNPCategory");
        }

        /// <summary>
        /// This API is used to query the mini program category list.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPCategoryRequest"/></param>
        /// <returns><see cref="DescribeMNPCategoryResponse"/></returns>
        public DescribeMNPCategoryResponse DescribeMNPCategorySync(DescribeMNPCategoryRequest req)
        {
            return InternalRequestAsync<DescribeMNPCategoryResponse>(req, "DescribeMNPCategory")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the domain allowlist/blocklist of a mini program.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPDomainACLRequest"/></param>
        /// <returns><see cref="DescribeMNPDomainACLResponse"/></returns>
        public Task<DescribeMNPDomainACLResponse> DescribeMNPDomainACL(DescribeMNPDomainACLRequest req)
        {
            return InternalRequestAsync<DescribeMNPDomainACLResponse>(req, "DescribeMNPDomainACL");
        }

        /// <summary>
        /// This API is used to query the domain allowlist/blocklist of a mini program.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPDomainACLRequest"/></param>
        /// <returns><see cref="DescribeMNPDomainACLResponse"/></returns>
        public DescribeMNPDomainACLResponse DescribeMNPDomainACLSync(DescribeMNPDomainACLRequest req)
        {
            return InternalRequestAsync<DescribeMNPDomainACLResponse>(req, "DescribeMNPDomainACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini program list.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPListRequest"/></param>
        /// <returns><see cref="DescribeMNPListResponse"/></returns>
        public Task<DescribeMNPListResponse> DescribeMNPList(DescribeMNPListRequest req)
        {
            return InternalRequestAsync<DescribeMNPListResponse>(req, "DescribeMNPList");
        }

        /// <summary>
        /// This API is used to query the mini program list.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPListRequest"/></param>
        /// <returns><see cref="DescribeMNPListResponse"/></returns>
        public DescribeMNPListResponse DescribeMNPListSync(DescribeMNPListRequest req)
        {
            return InternalRequestAsync<DescribeMNPListResponse>(req, "DescribeMNPList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the detailed mini program monthly active user data.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPMAUDataDetailRequest"/></param>
        /// <returns><see cref="DescribeMNPMAUDataDetailResponse"/></returns>
        public Task<DescribeMNPMAUDataDetailResponse> DescribeMNPMAUDataDetail(DescribeMNPMAUDataDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNPMAUDataDetailResponse>(req, "DescribeMNPMAUDataDetail");
        }

        /// <summary>
        /// This API is used to query the detailed mini program monthly active user data.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPMAUDataDetailRequest"/></param>
        /// <returns><see cref="DescribeMNPMAUDataDetailResponse"/></returns>
        public DescribeMNPMAUDataDetailResponse DescribeMNPMAUDataDetailSync(DescribeMNPMAUDataDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNPMAUDataDetailResponse>(req, "DescribeMNPMAUDataDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the time-series MAU data of a mini program.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPMAULineChartRequest"/></param>
        /// <returns><see cref="DescribeMNPMAULineChartResponse"/></returns>
        public Task<DescribeMNPMAULineChartResponse> DescribeMNPMAULineChart(DescribeMNPMAULineChartRequest req)
        {
            return InternalRequestAsync<DescribeMNPMAULineChartResponse>(req, "DescribeMNPMAULineChart");
        }

        /// <summary>
        /// This API is used to query the time-series MAU data of a mini program.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPMAULineChartRequest"/></param>
        /// <returns><see cref="DescribeMNPMAULineChartResponse"/></returns>
        public DescribeMNPMAULineChartResponse DescribeMNPMAULineChartSync(DescribeMNPMAULineChartRequest req)
        {
            return InternalRequestAsync<DescribeMNPMAULineChartResponse>(req, "DescribeMNPMAULineChart")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the MAU comparison data for a mini program between two months.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPMAUMetricCardRequest"/></param>
        /// <returns><see cref="DescribeMNPMAUMetricCardResponse"/></returns>
        public Task<DescribeMNPMAUMetricCardResponse> DescribeMNPMAUMetricCard(DescribeMNPMAUMetricCardRequest req)
        {
            return InternalRequestAsync<DescribeMNPMAUMetricCardResponse>(req, "DescribeMNPMAUMetricCard");
        }

        /// <summary>
        /// This API is used to query the MAU comparison data for a mini program between two months.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPMAUMetricCardRequest"/></param>
        /// <returns><see cref="DescribeMNPMAUMetricCardResponse"/></returns>
        public DescribeMNPMAUMetricCardResponse DescribeMNPMAUMetricCardSync(DescribeMNPMAUMetricCardRequest req)
        {
            return InternalRequestAsync<DescribeMNPMAUMetricCardResponse>(req, "DescribeMNPMAUMetricCard")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the download URL of the mini program package.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPOfflinePackageURLRequest"/></param>
        /// <returns><see cref="DescribeMNPOfflinePackageURLResponse"/></returns>
        public Task<DescribeMNPOfflinePackageURLResponse> DescribeMNPOfflinePackageURL(DescribeMNPOfflinePackageURLRequest req)
        {
            return InternalRequestAsync<DescribeMNPOfflinePackageURLResponse>(req, "DescribeMNPOfflinePackageURL");
        }

        /// <summary>
        /// This API is used to query the download URL of the mini program package.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPOfflinePackageURLRequest"/></param>
        /// <returns><see cref="DescribeMNPOfflinePackageURLResponse"/></returns>
        public DescribeMNPOfflinePackageURLResponse DescribeMNPOfflinePackageURLSync(DescribeMNPOfflinePackageURLRequest req)
        {
            return InternalRequestAsync<DescribeMNPOfflinePackageURLResponse>(req, "DescribeMNPOfflinePackageURL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the detailed mini program page visit data.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPPageAnalysisDetailRequest"/></param>
        /// <returns><see cref="DescribeMNPPageAnalysisDetailResponse"/></returns>
        public Task<DescribeMNPPageAnalysisDetailResponse> DescribeMNPPageAnalysisDetail(DescribeMNPPageAnalysisDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNPPageAnalysisDetailResponse>(req, "DescribeMNPPageAnalysisDetail");
        }

        /// <summary>
        /// This API is used to query the detailed mini program page visit data.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPPageAnalysisDetailRequest"/></param>
        /// <returns><see cref="DescribeMNPPageAnalysisDetailResponse"/></returns>
        public DescribeMNPPageAnalysisDetailResponse DescribeMNPPageAnalysisDetailSync(DescribeMNPPageAnalysisDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNPPageAnalysisDetailResponse>(req, "DescribeMNPPageAnalysisDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini program payment approval information.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPPaymentApprovalInfoRequest"/></param>
        /// <returns><see cref="DescribeMNPPaymentApprovalInfoResponse"/></returns>
        public Task<DescribeMNPPaymentApprovalInfoResponse> DescribeMNPPaymentApprovalInfo(DescribeMNPPaymentApprovalInfoRequest req)
        {
            return InternalRequestAsync<DescribeMNPPaymentApprovalInfoResponse>(req, "DescribeMNPPaymentApprovalInfo");
        }

        /// <summary>
        /// This API is used to query the mini program payment approval information.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPPaymentApprovalInfoRequest"/></param>
        /// <returns><see cref="DescribeMNPPaymentApprovalInfoResponse"/></returns>
        public DescribeMNPPaymentApprovalInfoResponse DescribeMNPPaymentApprovalInfoSync(DescribeMNPPaymentApprovalInfoRequest req)
        {
            return InternalRequestAsync<DescribeMNPPaymentApprovalInfoResponse>(req, "DescribeMNPPaymentApprovalInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini program preview details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPPreviewRequest"/></param>
        /// <returns><see cref="DescribeMNPPreviewResponse"/></returns>
        public Task<DescribeMNPPreviewResponse> DescribeMNPPreview(DescribeMNPPreviewRequest req)
        {
            return InternalRequestAsync<DescribeMNPPreviewResponse>(req, "DescribeMNPPreview");
        }

        /// <summary>
        /// This API is used to query the mini program preview details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPPreviewRequest"/></param>
        /// <returns><see cref="DescribeMNPPreviewResponse"/></returns>
        public DescribeMNPPreviewResponse DescribeMNPPreviewSync(DescribeMNPPreviewRequest req)
        {
            return InternalRequestAsync<DescribeMNPPreviewResponse>(req, "DescribeMNPPreview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the release version history of a mini program.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPReleasedVersionHistoryRequest"/></param>
        /// <returns><see cref="DescribeMNPReleasedVersionHistoryResponse"/></returns>
        public Task<DescribeMNPReleasedVersionHistoryResponse> DescribeMNPReleasedVersionHistory(DescribeMNPReleasedVersionHistoryRequest req)
        {
            return InternalRequestAsync<DescribeMNPReleasedVersionHistoryResponse>(req, "DescribeMNPReleasedVersionHistory");
        }

        /// <summary>
        /// This API is used to query the release version history of a mini program.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPReleasedVersionHistoryRequest"/></param>
        /// <returns><see cref="DescribeMNPReleasedVersionHistoryResponse"/></returns>
        public DescribeMNPReleasedVersionHistoryResponse DescribeMNPReleasedVersionHistorySync(DescribeMNPReleasedVersionHistoryRequest req)
        {
            return InternalRequestAsync<DescribeMNPReleasedVersionHistoryResponse>(req, "DescribeMNPReleasedVersionHistory")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the time-series visit data of a mini program within a given date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPReportDataLineChartRequest"/></param>
        /// <returns><see cref="DescribeMNPReportDataLineChartResponse"/></returns>
        public Task<DescribeMNPReportDataLineChartResponse> DescribeMNPReportDataLineChart(DescribeMNPReportDataLineChartRequest req)
        {
            return InternalRequestAsync<DescribeMNPReportDataLineChartResponse>(req, "DescribeMNPReportDataLineChart");
        }

        /// <summary>
        /// This API is used to query the time-series visit data of a mini program within a given date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPReportDataLineChartRequest"/></param>
        /// <returns><see cref="DescribeMNPReportDataLineChartResponse"/></returns>
        public DescribeMNPReportDataLineChartResponse DescribeMNPReportDataLineChartSync(DescribeMNPReportDataLineChartRequest req)
        {
            return InternalRequestAsync<DescribeMNPReportDataLineChartResponse>(req, "DescribeMNPReportDataLineChart")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the detailed mini program visit analysis data.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPReportDetailRequest"/></param>
        /// <returns><see cref="DescribeMNPReportDetailResponse"/></returns>
        public Task<DescribeMNPReportDetailResponse> DescribeMNPReportDetail(DescribeMNPReportDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNPReportDetailResponse>(req, "DescribeMNPReportDetail");
        }

        /// <summary>
        /// This API is used to query the detailed mini program visit analysis data.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPReportDetailRequest"/></param>
        /// <returns><see cref="DescribeMNPReportDetailResponse"/></returns>
        public DescribeMNPReportDetailResponse DescribeMNPReportDetailSync(DescribeMNPReportDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNPReportDetailResponse>(req, "DescribeMNPReportDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini program user retention data within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPRetentionDataRequest"/></param>
        /// <returns><see cref="DescribeMNPRetentionDataResponse"/></returns>
        public Task<DescribeMNPRetentionDataResponse> DescribeMNPRetentionData(DescribeMNPRetentionDataRequest req)
        {
            return InternalRequestAsync<DescribeMNPRetentionDataResponse>(req, "DescribeMNPRetentionData");
        }

        /// <summary>
        /// This API is used to query the mini program user retention data within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPRetentionDataRequest"/></param>
        /// <returns><see cref="DescribeMNPRetentionDataResponse"/></returns>
        public DescribeMNPRetentionDataResponse DescribeMNPRetentionDataSync(DescribeMNPRetentionDataRequest req)
        {
            return InternalRequestAsync<DescribeMNPRetentionDataResponse>(req, "DescribeMNPRetentionData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the details of a sensitive API permission request for a mini program.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPSensitiveAPIPermissionApprovalRequest"/></param>
        /// <returns><see cref="DescribeMNPSensitiveAPIPermissionApprovalResponse"/></returns>
        public Task<DescribeMNPSensitiveAPIPermissionApprovalResponse> DescribeMNPSensitiveAPIPermissionApproval(DescribeMNPSensitiveAPIPermissionApprovalRequest req)
        {
            return InternalRequestAsync<DescribeMNPSensitiveAPIPermissionApprovalResponse>(req, "DescribeMNPSensitiveAPIPermissionApproval");
        }

        /// <summary>
        /// This API is used to query the details of a sensitive API permission request for a mini program.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPSensitiveAPIPermissionApprovalRequest"/></param>
        /// <returns><see cref="DescribeMNPSensitiveAPIPermissionApprovalResponse"/></returns>
        public DescribeMNPSensitiveAPIPermissionApprovalResponse DescribeMNPSensitiveAPIPermissionApprovalSync(DescribeMNPSensitiveAPIPermissionApprovalRequest req)
        {
            return InternalRequestAsync<DescribeMNPSensitiveAPIPermissionApprovalResponse>(req, "DescribeMNPSensitiveAPIPermissionApproval")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query a list of permission requests to allow a mini program to call sensitive APIs.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPSensitiveAPIPermissionApprovalListRequest"/></param>
        /// <returns><see cref="DescribeMNPSensitiveAPIPermissionApprovalListResponse"/></returns>
        public Task<DescribeMNPSensitiveAPIPermissionApprovalListResponse> DescribeMNPSensitiveAPIPermissionApprovalList(DescribeMNPSensitiveAPIPermissionApprovalListRequest req)
        {
            return InternalRequestAsync<DescribeMNPSensitiveAPIPermissionApprovalListResponse>(req, "DescribeMNPSensitiveAPIPermissionApprovalList");
        }

        /// <summary>
        /// This API is used to query a list of permission requests to allow a mini program to call sensitive APIs.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPSensitiveAPIPermissionApprovalListRequest"/></param>
        /// <returns><see cref="DescribeMNPSensitiveAPIPermissionApprovalListResponse"/></returns>
        public DescribeMNPSensitiveAPIPermissionApprovalListResponse DescribeMNPSensitiveAPIPermissionApprovalListSync(DescribeMNPSensitiveAPIPermissionApprovalListRequest req)
        {
            return InternalRequestAsync<DescribeMNPSensitiveAPIPermissionApprovalListResponse>(req, "DescribeMNPSensitiveAPIPermissionApprovalList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of sensitive APIs that available to a mini program.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPSensitiveAPIPermissionListRequest"/></param>
        /// <returns><see cref="DescribeMNPSensitiveAPIPermissionListResponse"/></returns>
        public Task<DescribeMNPSensitiveAPIPermissionListResponse> DescribeMNPSensitiveAPIPermissionList(DescribeMNPSensitiveAPIPermissionListRequest req)
        {
            return InternalRequestAsync<DescribeMNPSensitiveAPIPermissionListResponse>(req, "DescribeMNPSensitiveAPIPermissionList");
        }

        /// <summary>
        /// This API is used to query the list of sensitive APIs that available to a mini program.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPSensitiveAPIPermissionListRequest"/></param>
        /// <returns><see cref="DescribeMNPSensitiveAPIPermissionListResponse"/></returns>
        public DescribeMNPSensitiveAPIPermissionListResponse DescribeMNPSensitiveAPIPermissionListSync(DescribeMNPSensitiveAPIPermissionListRequest req)
        {
            return InternalRequestAsync<DescribeMNPSensitiveAPIPermissionListResponse>(req, "DescribeMNPSensitiveAPIPermissionList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query mini program subscription message template details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPSubscribeMessageTemplateRequest"/></param>
        /// <returns><see cref="DescribeMNPSubscribeMessageTemplateResponse"/></returns>
        public Task<DescribeMNPSubscribeMessageTemplateResponse> DescribeMNPSubscribeMessageTemplate(DescribeMNPSubscribeMessageTemplateRequest req)
        {
            return InternalRequestAsync<DescribeMNPSubscribeMessageTemplateResponse>(req, "DescribeMNPSubscribeMessageTemplate");
        }

        /// <summary>
        /// This API is used to query mini program subscription message template details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPSubscribeMessageTemplateRequest"/></param>
        /// <returns><see cref="DescribeMNPSubscribeMessageTemplateResponse"/></returns>
        public DescribeMNPSubscribeMessageTemplateResponse DescribeMNPSubscribeMessageTemplateSync(DescribeMNPSubscribeMessageTemplateRequest req)
        {
            return InternalRequestAsync<DescribeMNPSubscribeMessageTemplateResponse>(req, "DescribeMNPSubscribeMessageTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query mini program subscription message template library details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPSubscribeMessageTemplateLibraryRequest"/></param>
        /// <returns><see cref="DescribeMNPSubscribeMessageTemplateLibraryResponse"/></returns>
        public Task<DescribeMNPSubscribeMessageTemplateLibraryResponse> DescribeMNPSubscribeMessageTemplateLibrary(DescribeMNPSubscribeMessageTemplateLibraryRequest req)
        {
            return InternalRequestAsync<DescribeMNPSubscribeMessageTemplateLibraryResponse>(req, "DescribeMNPSubscribeMessageTemplateLibrary");
        }

        /// <summary>
        /// This API is used to query mini program subscription message template library details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPSubscribeMessageTemplateLibraryRequest"/></param>
        /// <returns><see cref="DescribeMNPSubscribeMessageTemplateLibraryResponse"/></returns>
        public DescribeMNPSubscribeMessageTemplateLibraryResponse DescribeMNPSubscribeMessageTemplateLibrarySync(DescribeMNPSubscribeMessageTemplateLibraryRequest req)
        {
            return InternalRequestAsync<DescribeMNPSubscribeMessageTemplateLibraryResponse>(req, "DescribeMNPSubscribeMessageTemplateLibrary")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini program subscription message template library list.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPSubscribeMessageTemplateLibraryListRequest"/></param>
        /// <returns><see cref="DescribeMNPSubscribeMessageTemplateLibraryListResponse"/></returns>
        public Task<DescribeMNPSubscribeMessageTemplateLibraryListResponse> DescribeMNPSubscribeMessageTemplateLibraryList(DescribeMNPSubscribeMessageTemplateLibraryListRequest req)
        {
            return InternalRequestAsync<DescribeMNPSubscribeMessageTemplateLibraryListResponse>(req, "DescribeMNPSubscribeMessageTemplateLibraryList");
        }

        /// <summary>
        /// This API is used to query the mini program subscription message template library list.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPSubscribeMessageTemplateLibraryListRequest"/></param>
        /// <returns><see cref="DescribeMNPSubscribeMessageTemplateLibraryListResponse"/></returns>
        public DescribeMNPSubscribeMessageTemplateLibraryListResponse DescribeMNPSubscribeMessageTemplateLibraryListSync(DescribeMNPSubscribeMessageTemplateLibraryListRequest req)
        {
            return InternalRequestAsync<DescribeMNPSubscribeMessageTemplateLibraryListResponse>(req, "DescribeMNPSubscribeMessageTemplateLibraryList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini program subscription message template list.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPSubscribeMessageTemplateListRequest"/></param>
        /// <returns><see cref="DescribeMNPSubscribeMessageTemplateListResponse"/></returns>
        public Task<DescribeMNPSubscribeMessageTemplateListResponse> DescribeMNPSubscribeMessageTemplateList(DescribeMNPSubscribeMessageTemplateListRequest req)
        {
            return InternalRequestAsync<DescribeMNPSubscribeMessageTemplateListResponse>(req, "DescribeMNPSubscribeMessageTemplateList");
        }

        /// <summary>
        /// This API is used to query the mini program subscription message template list.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPSubscribeMessageTemplateListRequest"/></param>
        /// <returns><see cref="DescribeMNPSubscribeMessageTemplateListResponse"/></returns>
        public DescribeMNPSubscribeMessageTemplateListResponse DescribeMNPSubscribeMessageTemplateListSync(DescribeMNPSubscribeMessageTemplateListRequest req)
        {
            return InternalRequestAsync<DescribeMNPSubscribeMessageTemplateListResponse>(req, "DescribeMNPSubscribeMessageTemplateList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini program version creation results.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPVersionRequest"/></param>
        /// <returns><see cref="DescribeMNPVersionResponse"/></returns>
        public Task<DescribeMNPVersionResponse> DescribeMNPVersion(DescribeMNPVersionRequest req)
        {
            return InternalRequestAsync<DescribeMNPVersionResponse>(req, "DescribeMNPVersion");
        }

        /// <summary>
        /// This API is used to query the mini program version creation results.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPVersionRequest"/></param>
        /// <returns><see cref="DescribeMNPVersionResponse"/></returns>
        public DescribeMNPVersionResponse DescribeMNPVersionSync(DescribeMNPVersionRequest req)
        {
            return InternalRequestAsync<DescribeMNPVersionResponse>(req, "DescribeMNPVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query mini program version approval details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPVersionAuditDetailRequest"/></param>
        /// <returns><see cref="DescribeMNPVersionAuditDetailResponse"/></returns>
        public Task<DescribeMNPVersionAuditDetailResponse> DescribeMNPVersionAuditDetail(DescribeMNPVersionAuditDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNPVersionAuditDetailResponse>(req, "DescribeMNPVersionAuditDetail");
        }

        /// <summary>
        /// This API is used to query mini program version approval details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPVersionAuditDetailRequest"/></param>
        /// <returns><see cref="DescribeMNPVersionAuditDetailResponse"/></returns>
        public DescribeMNPVersionAuditDetailResponse DescribeMNPVersionAuditDetailSync(DescribeMNPVersionAuditDetailRequest req)
        {
            return InternalRequestAsync<DescribeMNPVersionAuditDetailResponse>(req, "DescribeMNPVersionAuditDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query mini program version approval records.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPVersionAuditListRequest"/></param>
        /// <returns><see cref="DescribeMNPVersionAuditListResponse"/></returns>
        public Task<DescribeMNPVersionAuditListResponse> DescribeMNPVersionAuditList(DescribeMNPVersionAuditListRequest req)
        {
            return InternalRequestAsync<DescribeMNPVersionAuditListResponse>(req, "DescribeMNPVersionAuditList");
        }

        /// <summary>
        /// This API is used to query mini program version approval records.
        /// </summary>
        /// <param name="req"><see cref="DescribeMNPVersionAuditListRequest"/></param>
        /// <returns><see cref="DescribeMNPVersionAuditListResponse"/></returns>
        public DescribeMNPVersionAuditListResponse DescribeMNPVersionAuditListSync(DescribeMNPVersionAuditListRequest req)
        {
            return InternalRequestAsync<DescribeMNPVersionAuditListResponse>(req, "DescribeMNPVersionAuditList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the mini program payment data details within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribePaymentDataDetailRequest"/></param>
        /// <returns><see cref="DescribePaymentDataDetailResponse"/></returns>
        public Task<DescribePaymentDataDetailResponse> DescribePaymentDataDetail(DescribePaymentDataDetailRequest req)
        {
            return InternalRequestAsync<DescribePaymentDataDetailResponse>(req, "DescribePaymentDataDetail");
        }

        /// <summary>
        /// This API is used to query the mini program payment data details within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribePaymentDataDetailRequest"/></param>
        /// <returns><see cref="DescribePaymentDataDetailResponse"/></returns>
        public DescribePaymentDataDetailResponse DescribePaymentDataDetailSync(DescribePaymentDataDetailRequest req)
        {
            return InternalRequestAsync<DescribePaymentDataDetailResponse>(req, "DescribePaymentDataDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the time-series payment data of a mini program.
        /// </summary>
        /// <param name="req"><see cref="DescribePaymentDataLineChartRequest"/></param>
        /// <returns><see cref="DescribePaymentDataLineChartResponse"/></returns>
        public Task<DescribePaymentDataLineChartResponse> DescribePaymentDataLineChart(DescribePaymentDataLineChartRequest req)
        {
            return InternalRequestAsync<DescribePaymentDataLineChartResponse>(req, "DescribePaymentDataLineChart");
        }

        /// <summary>
        /// This API is used to query the time-series payment data of a mini program.
        /// </summary>
        /// <param name="req"><see cref="DescribePaymentDataLineChartRequest"/></param>
        /// <returns><see cref="DescribePaymentDataLineChartResponse"/></returns>
        public DescribePaymentDataLineChartResponse DescribePaymentDataLineChartSync(DescribePaymentDataLineChartRequest req)
        {
            return InternalRequestAsync<DescribePaymentDataLineChartResponse>(req, "DescribePaymentDataLineChart")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query an overview of mini program payment data within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribePaymentDataOverviewRequest"/></param>
        /// <returns><see cref="DescribePaymentDataOverviewResponse"/></returns>
        public Task<DescribePaymentDataOverviewResponse> DescribePaymentDataOverview(DescribePaymentDataOverviewRequest req)
        {
            return InternalRequestAsync<DescribePaymentDataOverviewResponse>(req, "DescribePaymentDataOverview");
        }

        /// <summary>
        /// This API is used to query an overview of mini program payment data within a specified date range.
        /// </summary>
        /// <param name="req"><see cref="DescribePaymentDataOverviewRequest"/></param>
        /// <returns><see cref="DescribePaymentDataOverviewResponse"/></returns>
        public DescribePaymentDataOverviewResponse DescribePaymentDataOverviewSync(DescribePaymentDataOverviewRequest req)
        {
            return InternalRequestAsync<DescribePaymentDataOverviewResponse>(req, "DescribePaymentDataOverview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query a list of roles.
        /// </summary>
        /// <param name="req"><see cref="DescribeRoleListRequest"/></param>
        /// <returns><see cref="DescribeRoleListResponse"/></returns>
        public Task<DescribeRoleListResponse> DescribeRoleList(DescribeRoleListRequest req)
        {
            return InternalRequestAsync<DescribeRoleListResponse>(req, "DescribeRoleList");
        }

        /// <summary>
        /// This API is used to query a list of roles.
        /// </summary>
        /// <param name="req"><see cref="DescribeRoleListRequest"/></param>
        /// <returns><see cref="DescribeRoleListResponse"/></returns>
        public DescribeRoleListResponse DescribeRoleListSync(DescribeRoleListRequest req)
        {
            return InternalRequestAsync<DescribeRoleListResponse>(req, "DescribeRoleList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the team details.
        /// </summary>
        /// <param name="req"><see cref="DescribeTeamRequest"/></param>
        /// <returns><see cref="DescribeTeamResponse"/></returns>
        public Task<DescribeTeamResponse> DescribeTeam(DescribeTeamRequest req)
        {
            return InternalRequestAsync<DescribeTeamResponse>(req, "DescribeTeam");
        }

        /// <summary>
        /// This API is used to query the team details.
        /// </summary>
        /// <param name="req"><see cref="DescribeTeamRequest"/></param>
        /// <returns><see cref="DescribeTeamResponse"/></returns>
        public DescribeTeamResponse DescribeTeamSync(DescribeTeamRequest req)
        {
            return InternalRequestAsync<DescribeTeamResponse>(req, "DescribeTeam")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the teams.
        /// </summary>
        /// <param name="req"><see cref="DescribeTeamListRequest"/></param>
        /// <returns><see cref="DescribeTeamListResponse"/></returns>
        public Task<DescribeTeamListResponse> DescribeTeamList(DescribeTeamListRequest req)
        {
            return InternalRequestAsync<DescribeTeamListResponse>(req, "DescribeTeamList");
        }

        /// <summary>
        /// This API is used to query the teams.
        /// </summary>
        /// <param name="req"><see cref="DescribeTeamListRequest"/></param>
        /// <returns><see cref="DescribeTeamListResponse"/></returns>
        public DescribeTeamListResponse DescribeTeamListSync(DescribeTeamListRequest req)
        {
            return InternalRequestAsync<DescribeTeamListResponse>(req, "DescribeTeamList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query a list of team members.
        /// </summary>
        /// <param name="req"><see cref="DescribeTeamMemberListRequest"/></param>
        /// <returns><see cref="DescribeTeamMemberListResponse"/></returns>
        public Task<DescribeTeamMemberListResponse> DescribeTeamMemberList(DescribeTeamMemberListRequest req)
        {
            return InternalRequestAsync<DescribeTeamMemberListResponse>(req, "DescribeTeamMemberList");
        }

        /// <summary>
        /// This API is used to query a list of team members.
        /// </summary>
        /// <param name="req"><see cref="DescribeTeamMemberListRequest"/></param>
        /// <returns><see cref="DescribeTeamMemberListResponse"/></returns>
        public DescribeTeamMemberListResponse DescribeTeamMemberListSync(DescribeTeamMemberListRequest req)
        {
            return InternalRequestAsync<DescribeTeamMemberListResponse>(req, "DescribeTeamMemberList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain a temporary key for file uploads.
        /// </summary>
        /// <param name="req"><see cref="DescribeTempSecret4UploadFile2CosRequest"/></param>
        /// <returns><see cref="DescribeTempSecret4UploadFile2CosResponse"/></returns>
        public Task<DescribeTempSecret4UploadFile2CosResponse> DescribeTempSecret4UploadFile2Cos(DescribeTempSecret4UploadFile2CosRequest req)
        {
            return InternalRequestAsync<DescribeTempSecret4UploadFile2CosResponse>(req, "DescribeTempSecret4UploadFile2Cos");
        }

        /// <summary>
        /// This API is used to obtain a temporary key for file uploads.
        /// </summary>
        /// <param name="req"><see cref="DescribeTempSecret4UploadFile2CosRequest"/></param>
        /// <returns><see cref="DescribeTempSecret4UploadFile2CosResponse"/></returns>
        public DescribeTempSecret4UploadFile2CosResponse DescribeTempSecret4UploadFile2CosSync(DescribeTempSecret4UploadFile2CosRequest req)
        {
            return InternalRequestAsync<DescribeTempSecret4UploadFile2CosResponse>(req, "DescribeTempSecret4UploadFile2Cos")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the user details.
        /// </summary>
        /// <param name="req"><see cref="DescribeUserRequest"/></param>
        /// <returns><see cref="DescribeUserResponse"/></returns>
        public Task<DescribeUserResponse> DescribeUser(DescribeUserRequest req)
        {
            return InternalRequestAsync<DescribeUserResponse>(req, "DescribeUser");
        }

        /// <summary>
        /// This API is used to query the user details.
        /// </summary>
        /// <param name="req"><see cref="DescribeUserRequest"/></param>
        /// <returns><see cref="DescribeUserResponse"/></returns>
        public DescribeUserResponse DescribeUserSync(DescribeUserRequest req)
        {
            return InternalRequestAsync<DescribeUserResponse>(req, "DescribeUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query a list of users.
        /// </summary>
        /// <param name="req"><see cref="DescribeUserListRequest"/></param>
        /// <returns><see cref="DescribeUserListResponse"/></returns>
        public Task<DescribeUserListResponse> DescribeUserList(DescribeUserListRequest req)
        {
            return InternalRequestAsync<DescribeUserListResponse>(req, "DescribeUserList");
        }

        /// <summary>
        /// This API is used to query a list of users.
        /// </summary>
        /// <param name="req"><see cref="DescribeUserListRequest"/></param>
        /// <returns><see cref="DescribeUserListResponse"/></returns>
        public DescribeUserListResponse DescribeUserListSync(DescribeUserListRequest req)
        {
            return InternalRequestAsync<DescribeUserListResponse>(req, "DescribeUserList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to disable a superapp sensitive API.
        /// </summary>
        /// <param name="req"><see cref="DisableApplicationSensitiveAPIRequest"/></param>
        /// <returns><see cref="DisableApplicationSensitiveAPIResponse"/></returns>
        public Task<DisableApplicationSensitiveAPIResponse> DisableApplicationSensitiveAPI(DisableApplicationSensitiveAPIRequest req)
        {
            return InternalRequestAsync<DisableApplicationSensitiveAPIResponse>(req, "DisableApplicationSensitiveAPI");
        }

        /// <summary>
        /// This API is used to disable a superapp sensitive API.
        /// </summary>
        /// <param name="req"><see cref="DisableApplicationSensitiveAPIRequest"/></param>
        /// <returns><see cref="DisableApplicationSensitiveAPIResponse"/></returns>
        public DisableApplicationSensitiveAPIResponse DisableApplicationSensitiveAPISync(DisableApplicationSensitiveAPIRequest req)
        {
            return InternalRequestAsync<DisableApplicationSensitiveAPIResponse>(req, "DisableApplicationSensitiveAPI")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to allow the superapp to actively disable mini program payment.
        /// </summary>
        /// <param name="req"><see cref="DisableMNPPaymentRequest"/></param>
        /// <returns><see cref="DisableMNPPaymentResponse"/></returns>
        public Task<DisableMNPPaymentResponse> DisableMNPPayment(DisableMNPPaymentRequest req)
        {
            return InternalRequestAsync<DisableMNPPaymentResponse>(req, "DisableMNPPayment");
        }

        /// <summary>
        /// This API is used to allow the superapp to actively disable mini program payment.
        /// </summary>
        /// <param name="req"><see cref="DisableMNPPaymentRequest"/></param>
        /// <returns><see cref="DisableMNPPaymentResponse"/></returns>
        public DisableMNPPaymentResponse DisableMNPPaymentSync(DisableMNPPaymentRequest req)
        {
            return InternalRequestAsync<DisableMNPPaymentResponse>(req, "DisableMNPPayment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to enable a superapp sensitive API.
        /// </summary>
        /// <param name="req"><see cref="EnableApplicationSensitiveAPIRequest"/></param>
        /// <returns><see cref="EnableApplicationSensitiveAPIResponse"/></returns>
        public Task<EnableApplicationSensitiveAPIResponse> EnableApplicationSensitiveAPI(EnableApplicationSensitiveAPIRequest req)
        {
            return InternalRequestAsync<EnableApplicationSensitiveAPIResponse>(req, "EnableApplicationSensitiveAPI");
        }

        /// <summary>
        /// This API is used to enable a superapp sensitive API.
        /// </summary>
        /// <param name="req"><see cref="EnableApplicationSensitiveAPIRequest"/></param>
        /// <returns><see cref="EnableApplicationSensitiveAPIResponse"/></returns>
        public EnableApplicationSensitiveAPIResponse EnableApplicationSensitiveAPISync(EnableApplicationSensitiveAPIRequest req)
        {
            return InternalRequestAsync<EnableApplicationSensitiveAPIResponse>(req, "EnableApplicationSensitiveAPI")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to change the superapp information.
        /// </summary>
        /// <param name="req"><see cref="ModifyApplicationRequest"/></param>
        /// <returns><see cref="ModifyApplicationResponse"/></returns>
        public Task<ModifyApplicationResponse> ModifyApplication(ModifyApplicationRequest req)
        {
            return InternalRequestAsync<ModifyApplicationResponse>(req, "ModifyApplication");
        }

        /// <summary>
        /// This API is used to change the superapp information.
        /// </summary>
        /// <param name="req"><see cref="ModifyApplicationRequest"/></param>
        /// <returns><see cref="ModifyApplicationResponse"/></returns>
        public ModifyApplicationResponse ModifyApplicationSync(ModifyApplicationRequest req)
        {
            return InternalRequestAsync<ModifyApplicationResponse>(req, "ModifyApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to edit the configuration of a superapp.
        /// </summary>
        /// <param name="req"><see cref="ModifyApplicationConfigRequest"/></param>
        /// <returns><see cref="ModifyApplicationConfigResponse"/></returns>
        public Task<ModifyApplicationConfigResponse> ModifyApplicationConfig(ModifyApplicationConfigRequest req)
        {
            return InternalRequestAsync<ModifyApplicationConfigResponse>(req, "ModifyApplicationConfig");
        }

        /// <summary>
        /// This API is used to edit the configuration of a superapp.
        /// </summary>
        /// <param name="req"><see cref="ModifyApplicationConfigRequest"/></param>
        /// <returns><see cref="ModifyApplicationConfigResponse"/></returns>
        public ModifyApplicationConfigResponse ModifyApplicationConfigSync(ModifyApplicationConfigRequest req)
        {
            return InternalRequestAsync<ModifyApplicationConfigResponse>(req, "ModifyApplicationConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the domain allowlist or blocklist.
        /// </summary>
        /// <param name="req"><see cref="ModifyGlobalDomainRequest"/></param>
        /// <returns><see cref="ModifyGlobalDomainResponse"/></returns>
        public Task<ModifyGlobalDomainResponse> ModifyGlobalDomain(ModifyGlobalDomainRequest req)
        {
            return InternalRequestAsync<ModifyGlobalDomainResponse>(req, "ModifyGlobalDomain");
        }

        /// <summary>
        /// This API is used to modify the domain allowlist or blocklist.
        /// </summary>
        /// <param name="req"><see cref="ModifyGlobalDomainRequest"/></param>
        /// <returns><see cref="ModifyGlobalDomainResponse"/></returns>
        public ModifyGlobalDomainResponse ModifyGlobalDomainSync(ModifyGlobalDomainRequest req)
        {
            return InternalRequestAsync<ModifyGlobalDomainResponse>(req, "ModifyGlobalDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to edit the mini game information.
        /// </summary>
        /// <param name="req"><see cref="ModifyMNGRequest"/></param>
        /// <returns><see cref="ModifyMNGResponse"/></returns>
        public Task<ModifyMNGResponse> ModifyMNG(ModifyMNGRequest req)
        {
            return InternalRequestAsync<ModifyMNGResponse>(req, "ModifyMNG");
        }

        /// <summary>
        /// This API is used to edit the mini game information.
        /// </summary>
        /// <param name="req"><see cref="ModifyMNGRequest"/></param>
        /// <returns><see cref="ModifyMNGResponse"/></returns>
        public ModifyMNGResponse ModifyMNGSync(ModifyMNGRequest req)
        {
            return InternalRequestAsync<ModifyMNGResponse>(req, "ModifyMNG")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the secret key status of a mini game.
        /// </summary>
        /// <param name="req"><see cref="ModifyMNGAppSecretStatusRequest"/></param>
        /// <returns><see cref="ModifyMNGAppSecretStatusResponse"/></returns>
        public Task<ModifyMNGAppSecretStatusResponse> ModifyMNGAppSecretStatus(ModifyMNGAppSecretStatusRequest req)
        {
            return InternalRequestAsync<ModifyMNGAppSecretStatusResponse>(req, "ModifyMNGAppSecretStatus");
        }

        /// <summary>
        /// This API is used to modify the secret key status of a mini game.
        /// </summary>
        /// <param name="req"><see cref="ModifyMNGAppSecretStatusRequest"/></param>
        /// <returns><see cref="ModifyMNGAppSecretStatusResponse"/></returns>
        public ModifyMNGAppSecretStatusResponse ModifyMNGAppSecretStatusSync(ModifyMNGAppSecretStatusRequest req)
        {
            return InternalRequestAsync<ModifyMNGAppSecretStatusResponse>(req, "ModifyMNGAppSecretStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to edit the mini game domain information.
        /// </summary>
        /// <param name="req"><see cref="ModifyMNGDomainRequest"/></param>
        /// <returns><see cref="ModifyMNGDomainResponse"/></returns>
        public Task<ModifyMNGDomainResponse> ModifyMNGDomain(ModifyMNGDomainRequest req)
        {
            return InternalRequestAsync<ModifyMNGDomainResponse>(req, "ModifyMNGDomain");
        }

        /// <summary>
        /// This API is used to edit the mini game domain information.
        /// </summary>
        /// <param name="req"><see cref="ModifyMNGDomainRequest"/></param>
        /// <returns><see cref="ModifyMNGDomainResponse"/></returns>
        public ModifyMNGDomainResponse ModifyMNGDomainSync(ModifyMNGDomainRequest req)
        {
            return InternalRequestAsync<ModifyMNGDomainResponse>(req, "ModifyMNGDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to edit the mini program information.
        /// </summary>
        /// <param name="req"><see cref="ModifyMNPRequest"/></param>
        /// <returns><see cref="ModifyMNPResponse"/></returns>
        public Task<ModifyMNPResponse> ModifyMNP(ModifyMNPRequest req)
        {
            return InternalRequestAsync<ModifyMNPResponse>(req, "ModifyMNP");
        }

        /// <summary>
        /// This API is used to edit the mini program information.
        /// </summary>
        /// <param name="req"><see cref="ModifyMNPRequest"/></param>
        /// <returns><see cref="ModifyMNPResponse"/></returns>
        public ModifyMNPResponse ModifyMNPSync(ModifyMNPRequest req)
        {
            return InternalRequestAsync<ModifyMNPResponse>(req, "ModifyMNP")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the secret key status of a mini program.
        /// </summary>
        /// <param name="req"><see cref="ModifyMNPAppSecretStatusRequest"/></param>
        /// <returns><see cref="ModifyMNPAppSecretStatusResponse"/></returns>
        public Task<ModifyMNPAppSecretStatusResponse> ModifyMNPAppSecretStatus(ModifyMNPAppSecretStatusRequest req)
        {
            return InternalRequestAsync<ModifyMNPAppSecretStatusResponse>(req, "ModifyMNPAppSecretStatus");
        }

        /// <summary>
        /// This API is used to modify the secret key status of a mini program.
        /// </summary>
        /// <param name="req"><see cref="ModifyMNPAppSecretStatusRequest"/></param>
        /// <returns><see cref="ModifyMNPAppSecretStatusResponse"/></returns>
        public ModifyMNPAppSecretStatusResponse ModifyMNPAppSecretStatusSync(ModifyMNPAppSecretStatusRequest req)
        {
            return InternalRequestAsync<ModifyMNPAppSecretStatusResponse>(req, "ModifyMNPAppSecretStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to edit the mini program domain information.
        /// </summary>
        /// <param name="req"><see cref="ModifyMNPDomainRequest"/></param>
        /// <returns><see cref="ModifyMNPDomainResponse"/></returns>
        public Task<ModifyMNPDomainResponse> ModifyMNPDomain(ModifyMNPDomainRequest req)
        {
            return InternalRequestAsync<ModifyMNPDomainResponse>(req, "ModifyMNPDomain");
        }

        /// <summary>
        /// This API is used to edit the mini program domain information.
        /// </summary>
        /// <param name="req"><see cref="ModifyMNPDomainRequest"/></param>
        /// <returns><see cref="ModifyMNPDomainResponse"/></returns>
        public ModifyMNPDomainResponse ModifyMNPDomainSync(ModifyMNPDomainRequest req)
        {
            return InternalRequestAsync<ModifyMNPDomainResponse>(req, "ModifyMNPDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to change the team information.
        /// </summary>
        /// <param name="req"><see cref="ModifyTeamRequest"/></param>
        /// <returns><see cref="ModifyTeamResponse"/></returns>
        public Task<ModifyTeamResponse> ModifyTeam(ModifyTeamRequest req)
        {
            return InternalRequestAsync<ModifyTeamResponse>(req, "ModifyTeam");
        }

        /// <summary>
        /// This API is used to change the team information.
        /// </summary>
        /// <param name="req"><see cref="ModifyTeamRequest"/></param>
        /// <returns><see cref="ModifyTeamResponse"/></returns>
        public ModifyTeamResponse ModifyTeamSync(ModifyTeamRequest req)
        {
            return InternalRequestAsync<ModifyTeamResponse>(req, "ModifyTeam")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the team member information.
        /// </summary>
        /// <param name="req"><see cref="ModifyTeamMemberRequest"/></param>
        /// <returns><see cref="ModifyTeamMemberResponse"/></returns>
        public Task<ModifyTeamMemberResponse> ModifyTeamMember(ModifyTeamMemberRequest req)
        {
            return InternalRequestAsync<ModifyTeamMemberResponse>(req, "ModifyTeamMember");
        }

        /// <summary>
        /// This API is used to modify the team member information.
        /// </summary>
        /// <param name="req"><see cref="ModifyTeamMemberRequest"/></param>
        /// <returns><see cref="ModifyTeamMemberResponse"/></returns>
        public ModifyTeamMemberResponse ModifyTeamMemberSync(ModifyTeamMemberRequest req)
        {
            return InternalRequestAsync<ModifyTeamMemberResponse>(req, "ModifyTeamMember")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the user information.
        /// </summary>
        /// <param name="req"><see cref="ModifyUserRequest"/></param>
        /// <returns><see cref="ModifyUserResponse"/></returns>
        public Task<ModifyUserResponse> ModifyUser(ModifyUserRequest req)
        {
            return InternalRequestAsync<ModifyUserResponse>(req, "ModifyUser");
        }

        /// <summary>
        /// This API is used to modify the user information.
        /// </summary>
        /// <param name="req"><see cref="ModifyUserRequest"/></param>
        /// <returns><see cref="ModifyUserResponse"/></returns>
        public ModifyUserResponse ModifyUserSync(ModifyUserRequest req)
        {
            return InternalRequestAsync<ModifyUserResponse>(req, "ModifyUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to process mini program approval requests.
        /// </summary>
        /// <param name="req"><see cref="ProcessMNPApprovalRequest"/></param>
        /// <returns><see cref="ProcessMNPApprovalResponse"/></returns>
        public Task<ProcessMNPApprovalResponse> ProcessMNPApproval(ProcessMNPApprovalRequest req)
        {
            return InternalRequestAsync<ProcessMNPApprovalResponse>(req, "ProcessMNPApproval");
        }

        /// <summary>
        /// This API is used to process mini program approval requests.
        /// </summary>
        /// <param name="req"><see cref="ProcessMNPApprovalRequest"/></param>
        /// <returns><see cref="ProcessMNPApprovalResponse"/></returns>
        public ProcessMNPApprovalResponse ProcessMNPApprovalSync(ProcessMNPApprovalRequest req)
        {
            return InternalRequestAsync<ProcessMNPApprovalResponse>(req, "ProcessMNPApproval")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to process a sensitive API permission request for a mini program.
        /// </summary>
        /// <param name="req"><see cref="ProcessMNPSensitiveAPIPermissionApprovalRequest"/></param>
        /// <returns><see cref="ProcessMNPSensitiveAPIPermissionApprovalResponse"/></returns>
        public Task<ProcessMNPSensitiveAPIPermissionApprovalResponse> ProcessMNPSensitiveAPIPermissionApproval(ProcessMNPSensitiveAPIPermissionApprovalRequest req)
        {
            return InternalRequestAsync<ProcessMNPSensitiveAPIPermissionApprovalResponse>(req, "ProcessMNPSensitiveAPIPermissionApproval");
        }

        /// <summary>
        /// This API is used to process a sensitive API permission request for a mini program.
        /// </summary>
        /// <param name="req"><see cref="ProcessMNPSensitiveAPIPermissionApprovalRequest"/></param>
        /// <returns><see cref="ProcessMNPSensitiveAPIPermissionApprovalResponse"/></returns>
        public ProcessMNPSensitiveAPIPermissionApprovalResponse ProcessMNPSensitiveAPIPermissionApprovalSync(ProcessMNPSensitiveAPIPermissionApprovalRequest req)
        {
            return InternalRequestAsync<ProcessMNPSensitiveAPIPermissionApprovalResponse>(req, "ProcessMNPSensitiveAPIPermissionApproval")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the merchant information of a mini program.
        /// </summary>
        /// <param name="req"><see cref="QueryMNPMerchantInfoRequest"/></param>
        /// <returns><see cref="QueryMNPMerchantInfoResponse"/></returns>
        public Task<QueryMNPMerchantInfoResponse> QueryMNPMerchantInfo(QueryMNPMerchantInfoRequest req)
        {
            return InternalRequestAsync<QueryMNPMerchantInfoResponse>(req, "QueryMNPMerchantInfo");
        }

        /// <summary>
        /// This API is used to query the merchant information of a mini program.
        /// </summary>
        /// <param name="req"><see cref="QueryMNPMerchantInfoRequest"/></param>
        /// <returns><see cref="QueryMNPMerchantInfoResponse"/></returns>
        public QueryMNPMerchantInfoResponse QueryMNPMerchantInfoSync(QueryMNPMerchantInfoRequest req)
        {
            return InternalRequestAsync<QueryMNPMerchantInfoResponse>(req, "QueryMNPMerchantInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to release a mini game version.
        /// </summary>
        /// <param name="req"><see cref="ReleaseMNGVersionRequest"/></param>
        /// <returns><see cref="ReleaseMNGVersionResponse"/></returns>
        public Task<ReleaseMNGVersionResponse> ReleaseMNGVersion(ReleaseMNGVersionRequest req)
        {
            return InternalRequestAsync<ReleaseMNGVersionResponse>(req, "ReleaseMNGVersion");
        }

        /// <summary>
        /// This API is used to release a mini game version.
        /// </summary>
        /// <param name="req"><see cref="ReleaseMNGVersionRequest"/></param>
        /// <returns><see cref="ReleaseMNGVersionResponse"/></returns>
        public ReleaseMNGVersionResponse ReleaseMNGVersionSync(ReleaseMNGVersionRequest req)
        {
            return InternalRequestAsync<ReleaseMNGVersionResponse>(req, "ReleaseMNGVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to release a mini program version.
        /// </summary>
        /// <param name="req"><see cref="ReleaseMNPVersionRequest"/></param>
        /// <returns><see cref="ReleaseMNPVersionResponse"/></returns>
        public Task<ReleaseMNPVersionResponse> ReleaseMNPVersion(ReleaseMNPVersionRequest req)
        {
            return InternalRequestAsync<ReleaseMNPVersionResponse>(req, "ReleaseMNPVersion");
        }

        /// <summary>
        /// This API is used to release a mini program version.
        /// </summary>
        /// <param name="req"><see cref="ReleaseMNPVersionRequest"/></param>
        /// <returns><see cref="ReleaseMNPVersionResponse"/></returns>
        public ReleaseMNPVersionResponse ReleaseMNPVersionSync(ReleaseMNPVersionRequest req)
        {
            return InternalRequestAsync<ReleaseMNPVersionResponse>(req, "ReleaseMNPVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to remove a mini game.
        /// </summary>
        /// <param name="req"><see cref="RemoveMNGRequest"/></param>
        /// <returns><see cref="RemoveMNGResponse"/></returns>
        public Task<RemoveMNGResponse> RemoveMNG(RemoveMNGRequest req)
        {
            return InternalRequestAsync<RemoveMNGResponse>(req, "RemoveMNG");
        }

        /// <summary>
        /// This API is used to remove a mini game.
        /// </summary>
        /// <param name="req"><see cref="RemoveMNGRequest"/></param>
        /// <returns><see cref="RemoveMNGResponse"/></returns>
        public RemoveMNGResponse RemoveMNGSync(RemoveMNGRequest req)
        {
            return InternalRequestAsync<RemoveMNGResponse>(req, "RemoveMNG")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to remove a mini program.
        /// </summary>
        /// <param name="req"><see cref="RemoveMNPRequest"/></param>
        /// <returns><see cref="RemoveMNPResponse"/></returns>
        public Task<RemoveMNPResponse> RemoveMNP(RemoveMNPRequest req)
        {
            return InternalRequestAsync<RemoveMNPResponse>(req, "RemoveMNP");
        }

        /// <summary>
        /// This API is used to remove a mini program.
        /// </summary>
        /// <param name="req"><see cref="RemoveMNPRequest"/></param>
        /// <returns><see cref="RemoveMNPResponse"/></returns>
        public RemoveMNPResponse RemoveMNPSync(RemoveMNPRequest req)
        {
            return InternalRequestAsync<RemoveMNPResponse>(req, "RemoveMNP")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to request the activation of mini program payment.
        /// </summary>
        /// <param name="req"><see cref="RequestPaymentEnableRequest"/></param>
        /// <returns><see cref="RequestPaymentEnableResponse"/></returns>
        public Task<RequestPaymentEnableResponse> RequestPaymentEnable(RequestPaymentEnableRequest req)
        {
            return InternalRequestAsync<RequestPaymentEnableResponse>(req, "RequestPaymentEnable");
        }

        /// <summary>
        /// This API is used to request the activation of mini program payment.
        /// </summary>
        /// <param name="req"><see cref="RequestPaymentEnableRequest"/></param>
        /// <returns><see cref="RequestPaymentEnableResponse"/></returns>
        public RequestPaymentEnableResponse RequestPaymentEnableSync(RequestPaymentEnableRequest req)
        {
            return InternalRequestAsync<RequestPaymentEnableResponse>(req, "RequestPaymentEnable")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to request the binding of a payment merchant to a team.
        /// </summary>
        /// <param name="req"><see cref="RequestPaymentMerchantBindingRequest"/></param>
        /// <returns><see cref="RequestPaymentMerchantBindingResponse"/></returns>
        public Task<RequestPaymentMerchantBindingResponse> RequestPaymentMerchantBinding(RequestPaymentMerchantBindingRequest req)
        {
            return InternalRequestAsync<RequestPaymentMerchantBindingResponse>(req, "RequestPaymentMerchantBinding");
        }

        /// <summary>
        /// This API is used to request the binding of a payment merchant to a team.
        /// </summary>
        /// <param name="req"><see cref="RequestPaymentMerchantBindingRequest"/></param>
        /// <returns><see cref="RequestPaymentMerchantBindingResponse"/></returns>
        public RequestPaymentMerchantBindingResponse RequestPaymentMerchantBindingSync(RequestPaymentMerchantBindingRequest req)
        {
            return InternalRequestAsync<RequestPaymentMerchantBindingResponse>(req, "RequestPaymentMerchantBinding")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to reset a mini game secret key.
        /// </summary>
        /// <param name="req"><see cref="ResetMNGAppSecretRequest"/></param>
        /// <returns><see cref="ResetMNGAppSecretResponse"/></returns>
        public Task<ResetMNGAppSecretResponse> ResetMNGAppSecret(ResetMNGAppSecretRequest req)
        {
            return InternalRequestAsync<ResetMNGAppSecretResponse>(req, "ResetMNGAppSecret");
        }

        /// <summary>
        /// This API is used to reset a mini game secret key.
        /// </summary>
        /// <param name="req"><see cref="ResetMNGAppSecretRequest"/></param>
        /// <returns><see cref="ResetMNGAppSecretResponse"/></returns>
        public ResetMNGAppSecretResponse ResetMNGAppSecretSync(ResetMNGAppSecretRequest req)
        {
            return InternalRequestAsync<ResetMNGAppSecretResponse>(req, "ResetMNGAppSecret")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to reset a mini program secret key.
        /// </summary>
        /// <param name="req"><see cref="ResetMNPAppSecretRequest"/></param>
        /// <returns><see cref="ResetMNPAppSecretResponse"/></returns>
        public Task<ResetMNPAppSecretResponse> ResetMNPAppSecret(ResetMNPAppSecretRequest req)
        {
            return InternalRequestAsync<ResetMNPAppSecretResponse>(req, "ResetMNPAppSecret");
        }

        /// <summary>
        /// This API is used to reset a mini program secret key.
        /// </summary>
        /// <param name="req"><see cref="ResetMNPAppSecretRequest"/></param>
        /// <returns><see cref="ResetMNPAppSecretResponse"/></returns>
        public ResetMNPAppSecretResponse ResetMNPAppSecretSync(ResetMNPAppSecretRequest req)
        {
            return InternalRequestAsync<ResetMNPAppSecretResponse>(req, "ResetMNPAppSecret")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to roll back the released version of a mini game to a specified version.
        /// </summary>
        /// <param name="req"><see cref="RollbackMNGVersionRequest"/></param>
        /// <returns><see cref="RollbackMNGVersionResponse"/></returns>
        public Task<RollbackMNGVersionResponse> RollbackMNGVersion(RollbackMNGVersionRequest req)
        {
            return InternalRequestAsync<RollbackMNGVersionResponse>(req, "RollbackMNGVersion");
        }

        /// <summary>
        /// This API is used to roll back the released version of a mini game to a specified version.
        /// </summary>
        /// <param name="req"><see cref="RollbackMNGVersionRequest"/></param>
        /// <returns><see cref="RollbackMNGVersionResponse"/></returns>
        public RollbackMNGVersionResponse RollbackMNGVersionSync(RollbackMNGVersionRequest req)
        {
            return InternalRequestAsync<RollbackMNGVersionResponse>(req, "RollbackMNGVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to roll back the released version of a mini program to a specified version.
        /// </summary>
        /// <param name="req"><see cref="RollbackMNPVersionRequest"/></param>
        /// <returns><see cref="RollbackMNPVersionResponse"/></returns>
        public Task<RollbackMNPVersionResponse> RollbackMNPVersion(RollbackMNPVersionRequest req)
        {
            return InternalRequestAsync<RollbackMNPVersionResponse>(req, "RollbackMNPVersion");
        }

        /// <summary>
        /// This API is used to roll back the released version of a mini program to a specified version.
        /// </summary>
        /// <param name="req"><see cref="RollbackMNPVersionRequest"/></param>
        /// <returns><see cref="RollbackMNPVersionResponse"/></returns>
        public RollbackMNPVersionResponse RollbackMNPVersionSync(RollbackMNPVersionRequest req)
        {
            return InternalRequestAsync<RollbackMNPVersionResponse>(req, "RollbackMNPVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to allow a mini program team to actively unbind the payment merchant.
        /// </summary>
        /// <param name="req"><see cref="UnbindMNPPaymentMerchantRequest"/></param>
        /// <returns><see cref="UnbindMNPPaymentMerchantResponse"/></returns>
        public Task<UnbindMNPPaymentMerchantResponse> UnbindMNPPaymentMerchant(UnbindMNPPaymentMerchantRequest req)
        {
            return InternalRequestAsync<UnbindMNPPaymentMerchantResponse>(req, "UnbindMNPPaymentMerchant");
        }

        /// <summary>
        /// This API is used to allow a mini program team to actively unbind the payment merchant.
        /// </summary>
        /// <param name="req"><see cref="UnbindMNPPaymentMerchantRequest"/></param>
        /// <returns><see cref="UnbindMNPPaymentMerchantResponse"/></returns>
        public UnbindMNPPaymentMerchantResponse UnbindMNPPaymentMerchantSync(UnbindMNPPaymentMerchantRequest req)
        {
            return InternalRequestAsync<UnbindMNPPaymentMerchantResponse>(req, "UnbindMNPPaymentMerchant")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to allow the superapp to actively unbind the payment merchant.
        /// </summary>
        /// <param name="req"><see cref="UnbindPaymentMerchantRequest"/></param>
        /// <returns><see cref="UnbindPaymentMerchantResponse"/></returns>
        public Task<UnbindPaymentMerchantResponse> UnbindPaymentMerchant(UnbindPaymentMerchantRequest req)
        {
            return InternalRequestAsync<UnbindPaymentMerchantResponse>(req, "UnbindPaymentMerchant");
        }

        /// <summary>
        /// This API is used to allow the superapp to actively unbind the payment merchant.
        /// </summary>
        /// <param name="req"><see cref="UnbindPaymentMerchantRequest"/></param>
        /// <returns><see cref="UnbindPaymentMerchantResponse"/></returns>
        public UnbindPaymentMerchantResponse UnbindPaymentMerchantSync(UnbindPaymentMerchantRequest req)
        {
            return InternalRequestAsync<UnbindPaymentMerchantResponse>(req, "UnbindPaymentMerchant")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
