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

namespace TencentCloud.Cngw.V20230418
{

   using System.Threading.Tasks;
   using TencentCloud.Cngw.V20230418.Models;

   public class CngwClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "cngw.intl.tencentcloudapi.com";
       private const string version = "2023-04-18";
       private const string sdkVersion = "SDK_NET_3.0.1451";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public CngwClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.EN_US })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public CngwClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// This API is used to add a consumer group authorization to a resource (model API / MCP Server).
        /// </summary>
        /// <param name="req"><see cref="AddCloudNativeAPIGatewayConsumerGroupAuthRequest"/></param>
        /// <returns><see cref="AddCloudNativeAPIGatewayConsumerGroupAuthResponse"/></returns>
        public Task<AddCloudNativeAPIGatewayConsumerGroupAuthResponse> AddCloudNativeAPIGatewayConsumerGroupAuth(AddCloudNativeAPIGatewayConsumerGroupAuthRequest req)
        {
            return InternalRequestAsync<AddCloudNativeAPIGatewayConsumerGroupAuthResponse>(req, "AddCloudNativeAPIGatewayConsumerGroupAuth");
        }

        /// <summary>
        /// This API is used to add a consumer group authorization to a resource (model API / MCP Server).
        /// </summary>
        /// <param name="req"><see cref="AddCloudNativeAPIGatewayConsumerGroupAuthRequest"/></param>
        /// <returns><see cref="AddCloudNativeAPIGatewayConsumerGroupAuthResponse"/></returns>
        public AddCloudNativeAPIGatewayConsumerGroupAuthResponse AddCloudNativeAPIGatewayConsumerGroupAuthSync(AddCloudNativeAPIGatewayConsumerGroupAuthRequest req)
        {
            return InternalRequestAsync<AddCloudNativeAPIGatewayConsumerGroupAuthResponse>(req, "AddCloudNativeAPIGatewayConsumerGroupAuth")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to add a consumer to a consumer group.
        /// </summary>
        /// <param name="req"><see cref="AddCloudNativeAPIGatewayConsumerInGroupRequest"/></param>
        /// <returns><see cref="AddCloudNativeAPIGatewayConsumerInGroupResponse"/></returns>
        public Task<AddCloudNativeAPIGatewayConsumerInGroupResponse> AddCloudNativeAPIGatewayConsumerInGroup(AddCloudNativeAPIGatewayConsumerInGroupRequest req)
        {
            return InternalRequestAsync<AddCloudNativeAPIGatewayConsumerInGroupResponse>(req, "AddCloudNativeAPIGatewayConsumerInGroup");
        }

        /// <summary>
        /// This API is used to add a consumer to a consumer group.
        /// </summary>
        /// <param name="req"><see cref="AddCloudNativeAPIGatewayConsumerInGroupRequest"/></param>
        /// <returns><see cref="AddCloudNativeAPIGatewayConsumerInGroupResponse"/></returns>
        public AddCloudNativeAPIGatewayConsumerInGroupResponse AddCloudNativeAPIGatewayConsumerInGroupSync(AddCloudNativeAPIGatewayConsumerInGroupRequest req)
        {
            return InternalRequestAsync<AddCloudNativeAPIGatewayConsumerInGroupResponse>(req, "AddCloudNativeAPIGatewayConsumerInGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a cache policy for a model API.
        /// </summary>
        /// <param name="req"><see cref="ApplyCloudNativeAPIGatewayLLMCacheRequest"/></param>
        /// <returns><see cref="ApplyCloudNativeAPIGatewayLLMCacheResponse"/></returns>
        public Task<ApplyCloudNativeAPIGatewayLLMCacheResponse> ApplyCloudNativeAPIGatewayLLMCache(ApplyCloudNativeAPIGatewayLLMCacheRequest req)
        {
            return InternalRequestAsync<ApplyCloudNativeAPIGatewayLLMCacheResponse>(req, "ApplyCloudNativeAPIGatewayLLMCache");
        }

        /// <summary>
        /// This API is used to create a cache policy for a model API.
        /// </summary>
        /// <param name="req"><see cref="ApplyCloudNativeAPIGatewayLLMCacheRequest"/></param>
        /// <returns><see cref="ApplyCloudNativeAPIGatewayLLMCacheResponse"/></returns>
        public ApplyCloudNativeAPIGatewayLLMCacheResponse ApplyCloudNativeAPIGatewayLLMCacheSync(ApplyCloudNativeAPIGatewayLLMCacheRequest req)
        {
            return InternalRequestAsync<ApplyCloudNativeAPIGatewayLLMCacheResponse>(req, "ApplyCloudNativeAPIGatewayLLMCache")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to add reference relationships between keys and resources.
        /// </summary>
        /// <param name="req"><see cref="BindCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="BindCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public Task<BindCloudNativeAPIGatewaySecretKeyResponse> BindCloudNativeAPIGatewaySecretKey(BindCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<BindCloudNativeAPIGatewaySecretKeyResponse>(req, "BindCloudNativeAPIGatewaySecretKey");
        }

        /// <summary>
        /// This API is used to add reference relationships between keys and resources.
        /// </summary>
        /// <param name="req"><see cref="BindCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="BindCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public BindCloudNativeAPIGatewaySecretKeyResponse BindCloudNativeAPIGatewaySecretKeySync(BindCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<BindCloudNativeAPIGatewaySecretKeyResponse>(req, "BindCloudNativeAPIGatewaySecretKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to check whether AI gateway quotas conflict.
        /// </summary>
        /// <param name="req"><see cref="CheckCloudNativeAPIGatewayAIQuotaConflictRequest"/></param>
        /// <returns><see cref="CheckCloudNativeAPIGatewayAIQuotaConflictResponse"/></returns>
        public Task<CheckCloudNativeAPIGatewayAIQuotaConflictResponse> CheckCloudNativeAPIGatewayAIQuotaConflict(CheckCloudNativeAPIGatewayAIQuotaConflictRequest req)
        {
            return InternalRequestAsync<CheckCloudNativeAPIGatewayAIQuotaConflictResponse>(req, "CheckCloudNativeAPIGatewayAIQuotaConflict");
        }

        /// <summary>
        /// This API is used to check whether AI gateway quotas conflict.
        /// </summary>
        /// <param name="req"><see cref="CheckCloudNativeAPIGatewayAIQuotaConflictRequest"/></param>
        /// <returns><see cref="CheckCloudNativeAPIGatewayAIQuotaConflictResponse"/></returns>
        public CheckCloudNativeAPIGatewayAIQuotaConflictResponse CheckCloudNativeAPIGatewayAIQuotaConflictSync(CheckCloudNativeAPIGatewayAIQuotaConflictRequest req)
        {
            return InternalRequestAsync<CheckCloudNativeAPIGatewayAIQuotaConflictResponse>(req, "CheckCloudNativeAPIGatewayAIQuotaConflict")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain COS-related information before uploading a plugin.
        /// </summary>
        /// <param name="req"><see cref="CheckCloudNativeAPIGatewayMCPRouteMatchRequest"/></param>
        /// <returns><see cref="CheckCloudNativeAPIGatewayMCPRouteMatchResponse"/></returns>
        public Task<CheckCloudNativeAPIGatewayMCPRouteMatchResponse> CheckCloudNativeAPIGatewayMCPRouteMatch(CheckCloudNativeAPIGatewayMCPRouteMatchRequest req)
        {
            return InternalRequestAsync<CheckCloudNativeAPIGatewayMCPRouteMatchResponse>(req, "CheckCloudNativeAPIGatewayMCPRouteMatch");
        }

        /// <summary>
        /// This API is used to obtain COS-related information before uploading a plugin.
        /// </summary>
        /// <param name="req"><see cref="CheckCloudNativeAPIGatewayMCPRouteMatchRequest"/></param>
        /// <returns><see cref="CheckCloudNativeAPIGatewayMCPRouteMatchResponse"/></returns>
        public CheckCloudNativeAPIGatewayMCPRouteMatchResponse CheckCloudNativeAPIGatewayMCPRouteMatchSync(CheckCloudNativeAPIGatewayMCPRouteMatchRequest req)
        {
            return InternalRequestAsync<CheckCloudNativeAPIGatewayMCPRouteMatchResponse>(req, "CheckCloudNativeAPIGatewayMCPRouteMatch")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify a cloud-native intelligent gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="CheckCloudNativeAPIGatewayMCPToolVersionExistRequest"/></param>
        /// <returns><see cref="CheckCloudNativeAPIGatewayMCPToolVersionExistResponse"/></returns>
        public Task<CheckCloudNativeAPIGatewayMCPToolVersionExistResponse> CheckCloudNativeAPIGatewayMCPToolVersionExist(CheckCloudNativeAPIGatewayMCPToolVersionExistRequest req)
        {
            return InternalRequestAsync<CheckCloudNativeAPIGatewayMCPToolVersionExistResponse>(req, "CheckCloudNativeAPIGatewayMCPToolVersionExist");
        }

        /// <summary>
        /// This API is used to modify a cloud-native intelligent gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="CheckCloudNativeAPIGatewayMCPToolVersionExistRequest"/></param>
        /// <returns><see cref="CheckCloudNativeAPIGatewayMCPToolVersionExistResponse"/></returns>
        public CheckCloudNativeAPIGatewayMCPToolVersionExistResponse CheckCloudNativeAPIGatewayMCPToolVersionExistSync(CheckCloudNativeAPIGatewayMCPToolVersionExistRequest req)
        {
            return InternalRequestAsync<CheckCloudNativeAPIGatewayMCPToolVersionExistResponse>(req, "CheckCloudNativeAPIGatewayMCPToolVersionExist")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify a cloud-native intelligent gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="CompareCloudNativeAPIGatewayMCPToolVersionRequest"/></param>
        /// <returns><see cref="CompareCloudNativeAPIGatewayMCPToolVersionResponse"/></returns>
        public Task<CompareCloudNativeAPIGatewayMCPToolVersionResponse> CompareCloudNativeAPIGatewayMCPToolVersion(CompareCloudNativeAPIGatewayMCPToolVersionRequest req)
        {
            return InternalRequestAsync<CompareCloudNativeAPIGatewayMCPToolVersionResponse>(req, "CompareCloudNativeAPIGatewayMCPToolVersion");
        }

        /// <summary>
        /// This API is used to modify a cloud-native intelligent gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="CompareCloudNativeAPIGatewayMCPToolVersionRequest"/></param>
        /// <returns><see cref="CompareCloudNativeAPIGatewayMCPToolVersionResponse"/></returns>
        public CompareCloudNativeAPIGatewayMCPToolVersionResponse CompareCloudNativeAPIGatewayMCPToolVersionSync(CompareCloudNativeAPIGatewayMCPToolVersionRequest req)
        {
            return InternalRequestAsync<CompareCloudNativeAPIGatewayMCPToolVersionResponse>(req, "CompareCloudNativeAPIGatewayMCPToolVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a custom security service policy. It supports direction-based review, external authentication, review windows, and priorities. Starting from version 3.9.9, a maximum of 50 policies can be bound to each capability of each resource in total. PII is counted separately for logs and forwarding. Repeated binding of the same resource and policy does not occupy additional quota. If the limit is exceeded, LimitExceeded.LimitExceeded is returned.
        /// </summary>
        /// <param name="req"><see cref="CreateAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="CreateAIGWCustomGuardrailPolicyResponse"/></returns>
        public Task<CreateAIGWCustomGuardrailPolicyResponse> CreateAIGWCustomGuardrailPolicy(CreateAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<CreateAIGWCustomGuardrailPolicyResponse>(req, "CreateAIGWCustomGuardrailPolicy");
        }

        /// <summary>
        /// This API is used to create a custom security service policy. It supports direction-based review, external authentication, review windows, and priorities. Starting from version 3.9.9, a maximum of 50 policies can be bound to each capability of each resource in total. PII is counted separately for logs and forwarding. Repeated binding of the same resource and policy does not occupy additional quota. If the limit is exceeded, LimitExceeded.LimitExceeded is returned.
        /// </summary>
        /// <param name="req"><see cref="CreateAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="CreateAIGWCustomGuardrailPolicyResponse"/></returns>
        public CreateAIGWCustomGuardrailPolicyResponse CreateAIGWCustomGuardrailPolicySync(CreateAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<CreateAIGWCustomGuardrailPolicyResponse>(req, "CreateAIGWCustomGuardrailPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create an AUTO route recommendation for a specified gateway instance.
        /// </summary>
        /// <param name="req"><see cref="CreateAIGWLLMAutoRouteRecommendationRequest"/></param>
        /// <returns><see cref="CreateAIGWLLMAutoRouteRecommendationResponse"/></returns>
        public Task<CreateAIGWLLMAutoRouteRecommendationResponse> CreateAIGWLLMAutoRouteRecommendation(CreateAIGWLLMAutoRouteRecommendationRequest req)
        {
            return InternalRequestAsync<CreateAIGWLLMAutoRouteRecommendationResponse>(req, "CreateAIGWLLMAutoRouteRecommendation");
        }

        /// <summary>
        /// This API is used to create an AUTO route recommendation for a specified gateway instance.
        /// </summary>
        /// <param name="req"><see cref="CreateAIGWLLMAutoRouteRecommendationRequest"/></param>
        /// <returns><see cref="CreateAIGWLLMAutoRouteRecommendationResponse"/></returns>
        public CreateAIGWLLMAutoRouteRecommendationResponse CreateAIGWLLMAutoRouteRecommendationSync(CreateAIGWLLMAutoRouteRecommendationRequest req)
        {
            return InternalRequestAsync<CreateAIGWLLMAutoRouteRecommendationResponse>(req, "CreateAIGWLLMAutoRouteRecommendation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create an AI gateway model access group.
        /// </summary>
        /// <param name="req"><see cref="CreateAIGWMAGRequest"/></param>
        /// <returns><see cref="CreateAIGWMAGResponse"/></returns>
        public Task<CreateAIGWMAGResponse> CreateAIGWMAG(CreateAIGWMAGRequest req)
        {
            return InternalRequestAsync<CreateAIGWMAGResponse>(req, "CreateAIGWMAG");
        }

        /// <summary>
        /// This API is used to create an AI gateway model access group.
        /// </summary>
        /// <param name="req"><see cref="CreateAIGWMAGRequest"/></param>
        /// <returns><see cref="CreateAIGWMAGResponse"/></returns>
        public CreateAIGWMAGResponse CreateAIGWMAGSync(CreateAIGWMAGRequest req)
        {
            return InternalRequestAsync<CreateAIGWMAGResponse>(req, "CreateAIGWMAG")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create AI gateway quotas.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayAIQuotaRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayAIQuotaResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayAIQuotaResponse> CreateCloudNativeAPIGatewayAIQuota(CreateCloudNativeAPIGatewayAIQuotaRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayAIQuotaResponse>(req, "CreateCloudNativeAPIGatewayAIQuota");
        }

        /// <summary>
        /// This API is used to create AI gateway quotas.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayAIQuotaRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayAIQuotaResponse"/></returns>
        public CreateCloudNativeAPIGatewayAIQuotaResponse CreateCloudNativeAPIGatewayAIQuotaSync(CreateCloudNativeAPIGatewayAIQuotaRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayAIQuotaResponse>(req, "CreateCloudNativeAPIGatewayAIQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create an AI service source for a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayAIServiceSourceRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayAIServiceSourceResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayAIServiceSourceResponse> CreateCloudNativeAPIGatewayAIServiceSource(CreateCloudNativeAPIGatewayAIServiceSourceRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayAIServiceSourceResponse>(req, "CreateCloudNativeAPIGatewayAIServiceSource");
        }

        /// <summary>
        /// This API is used to create an AI service source for a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayAIServiceSourceRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayAIServiceSourceResponse"/></returns>
        public CreateCloudNativeAPIGatewayAIServiceSourceResponse CreateCloudNativeAPIGatewayAIServiceSourceSync(CreateCloudNativeAPIGatewayAIServiceSourceRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayAIServiceSourceResponse>(req, "CreateCloudNativeAPIGatewayAIServiceSource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create an AI gateway consumer.
        /// [Consumer API Key Validity v1.0.7] When SecretBindType=AutoGenerate, AutoSecretKey supports an optional Validity, and the validity rules are the same as those for single creation. For Explicit Existing/None, AutoSecretKey is not allowed. If SecretBindType is omitted, the legacy binding inference is used, and AutoSecretKey is not processed. The returned ID is the consumer ID, not the key ID.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayConsumerResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayConsumerResponse> CreateCloudNativeAPIGatewayConsumer(CreateCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayConsumerResponse>(req, "CreateCloudNativeAPIGatewayConsumer");
        }

        /// <summary>
        /// This API is used to create an AI gateway consumer.
        /// [Consumer API Key Validity v1.0.7] When SecretBindType=AutoGenerate, AutoSecretKey supports an optional Validity, and the validity rules are the same as those for single creation. For Explicit Existing/None, AutoSecretKey is not allowed. If SecretBindType is omitted, the legacy binding inference is used, and AutoSecretKey is not processed. The returned ID is the consumer ID, not the key ID.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayConsumerResponse"/></returns>
        public CreateCloudNativeAPIGatewayConsumerResponse CreateCloudNativeAPIGatewayConsumerSync(CreateCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayConsumerResponse>(req, "CreateCloudNativeAPIGatewayConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create an AI gateway consumer group.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayConsumerGroupResponse> CreateCloudNativeAPIGatewayConsumerGroup(CreateCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayConsumerGroupResponse>(req, "CreateCloudNativeAPIGatewayConsumerGroup");
        }

        /// <summary>
        /// This API is used to create an AI gateway consumer group.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public CreateCloudNativeAPIGatewayConsumerGroupResponse CreateCloudNativeAPIGatewayConsumerGroupSync(CreateCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayConsumerGroupResponse>(req, "CreateCloudNativeAPIGatewayConsumerGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create an LLM model API. AUTO intelligent routing can enable intelligent compression through ModelServiceRoute.AutoRouteConfig.CompressionEnabled, which requires the Chat scenario, gateway version 3.9.9 or later, and context compression capability. CompressionStatus and CompressionError are read-only query fields and are ignored when submitted. Sensitive information routing can reference enabled content security policies that cover this model API through SensitiveWordRoute.PolicyIds.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayLLMModelAPIResponse> CreateCloudNativeAPIGatewayLLMModelAPI(CreateCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayLLMModelAPIResponse>(req, "CreateCloudNativeAPIGatewayLLMModelAPI");
        }

        /// <summary>
        /// This API is used to create an LLM model API. AUTO intelligent routing can enable intelligent compression through ModelServiceRoute.AutoRouteConfig.CompressionEnabled, which requires the Chat scenario, gateway version 3.9.9 or later, and context compression capability. CompressionStatus and CompressionError are read-only query fields and are ignored when submitted. Sensitive information routing can reference enabled content security policies that cover this model API through SensitiveWordRoute.PolicyIds.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public CreateCloudNativeAPIGatewayLLMModelAPIResponse CreateCloudNativeAPIGatewayLLMModelAPISync(CreateCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayLLMModelAPIResponse>(req, "CreateCloudNativeAPIGatewayLLMModelAPI")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create AI gateway model unit price configurations.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayLLMModelPriceRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayLLMModelPriceResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayLLMModelPriceResponse> CreateCloudNativeAPIGatewayLLMModelPrice(CreateCloudNativeAPIGatewayLLMModelPriceRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayLLMModelPriceResponse>(req, "CreateCloudNativeAPIGatewayLLMModelPrice");
        }

        /// <summary>
        /// This API is used to create AI gateway model unit price configurations.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayLLMModelPriceRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayLLMModelPriceResponse"/></returns>
        public CreateCloudNativeAPIGatewayLLMModelPriceResponse CreateCloudNativeAPIGatewayLLMModelPriceSync(CreateCloudNativeAPIGatewayLLMModelPriceRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayLLMModelPriceResponse>(req, "CreateCloudNativeAPIGatewayLLMModelPrice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create an LLM model service in a specified gateway instance. The Name must be unique within the same gateway. You can choose whether to disable upstream compression negotiation for providers that explicitly request gzip.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayLLMModelServiceResponse> CreateCloudNativeAPIGatewayLLMModelService(CreateCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayLLMModelServiceResponse>(req, "CreateCloudNativeAPIGatewayLLMModelService");
        }

        /// <summary>
        /// This API is used to create an LLM model service in a specified gateway instance. The Name must be unique within the same gateway. You can choose whether to disable upstream compression negotiation for providers that explicitly request gzip.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public CreateCloudNativeAPIGatewayLLMModelServiceResponse CreateCloudNativeAPIGatewayLLMModelServiceSync(CreateCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayLLMModelServiceResponse>(req, "CreateCloudNativeAPIGatewayLLMModelService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain COS-related information before uploading a plugin.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayMCPRouteRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayMCPRouteResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayMCPRouteResponse> CreateCloudNativeAPIGatewayMCPRoute(CreateCloudNativeAPIGatewayMCPRouteRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayMCPRouteResponse>(req, "CreateCloudNativeAPIGatewayMCPRoute");
        }

        /// <summary>
        /// This API is used to obtain COS-related information before uploading a plugin.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayMCPRouteRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayMCPRouteResponse"/></returns>
        public CreateCloudNativeAPIGatewayMCPRouteResponse CreateCloudNativeAPIGatewayMCPRouteSync(CreateCloudNativeAPIGatewayMCPRouteRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayMCPRouteResponse>(req, "CreateCloudNativeAPIGatewayMCPRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create an AI Gateway MCP Server.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayMCPServerRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayMCPServerResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayMCPServerResponse> CreateCloudNativeAPIGatewayMCPServer(CreateCloudNativeAPIGatewayMCPServerRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayMCPServerResponse>(req, "CreateCloudNativeAPIGatewayMCPServer");
        }

        /// <summary>
        /// This API is used to create an AI Gateway MCP Server.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayMCPServerRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayMCPServerResponse"/></returns>
        public CreateCloudNativeAPIGatewayMCPServerResponse CreateCloudNativeAPIGatewayMCPServerSync(CreateCloudNativeAPIGatewayMCPServerRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayMCPServerResponse>(req, "CreateCloudNativeAPIGatewayMCPServer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create an AI Gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayMCPToolRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayMCPToolResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayMCPToolResponse> CreateCloudNativeAPIGatewayMCPTool(CreateCloudNativeAPIGatewayMCPToolRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayMCPToolResponse>(req, "CreateCloudNativeAPIGatewayMCPTool");
        }

        /// <summary>
        /// This API is used to create an AI Gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayMCPToolRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayMCPToolResponse"/></returns>
        public CreateCloudNativeAPIGatewayMCPToolResponse CreateCloudNativeAPIGatewayMCPToolSync(CreateCloudNativeAPIGatewayMCPToolRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayMCPToolResponse>(req, "CreateCloudNativeAPIGatewayMCPTool")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a consumer key.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewaySecretKeyResponse> CreateCloudNativeAPIGatewaySecretKey(CreateCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewaySecretKeyResponse>(req, "CreateCloudNativeAPIGatewaySecretKey");
        }

        /// <summary>
        /// This API is used to create a consumer key.
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public CreateCloudNativeAPIGatewaySecretKeyResponse CreateCloudNativeAPIGatewaySecretKeySync(CreateCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewaySecretKeyResponse>(req, "CreateCloudNativeAPIGatewaySecretKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create or modify the access control of a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="CreateOrModifyCloudNativeAPIGatewayIPRestrictionRequest"/></param>
        /// <returns><see cref="CreateOrModifyCloudNativeAPIGatewayIPRestrictionResponse"/></returns>
        public Task<CreateOrModifyCloudNativeAPIGatewayIPRestrictionResponse> CreateOrModifyCloudNativeAPIGatewayIPRestriction(CreateOrModifyCloudNativeAPIGatewayIPRestrictionRequest req)
        {
            return InternalRequestAsync<CreateOrModifyCloudNativeAPIGatewayIPRestrictionResponse>(req, "CreateOrModifyCloudNativeAPIGatewayIPRestriction");
        }

        /// <summary>
        /// This API is used to create or modify the access control of a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="CreateOrModifyCloudNativeAPIGatewayIPRestrictionRequest"/></param>
        /// <returns><see cref="CreateOrModifyCloudNativeAPIGatewayIPRestrictionResponse"/></returns>
        public CreateOrModifyCloudNativeAPIGatewayIPRestrictionResponse CreateOrModifyCloudNativeAPIGatewayIPRestrictionSync(CreateOrModifyCloudNativeAPIGatewayIPRestrictionRequest req)
        {
            return InternalRequestAsync<CreateOrModifyCloudNativeAPIGatewayIPRestrictionResponse>(req, "CreateOrModifyCloudNativeAPIGatewayIPRestriction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to first clean up the Route plugin projection of the policy, and then delete the policy and its bindings. If the cleanup fails, Result.Success=false is returned, and the policy is retained for retry after troubleshooting. The bound model, MCP, Agent, or audit engine service is not deleted. The gateway must meet the minimum version 3.9.6, and cngw-ai-custom-guardrail must be installed, enabled, and loaded. Creation, modification, and deletion require the gateway to be in a stable Running state. Policies cannot be modified during upgrade, rollback, or upgrade cancellation.
        /// 
        /// This product is cngw, and its version is 2023-04-18. Configure common parameters and signatures according to TencentCloud API specifications. In API Explorer, select the target environment. The sample request body contains only business parameters, and the Chinese diagnostic sample assumes the common parameter Language=zh-CN. All business fields in the response are located in Response.Result, and Response.RequestId is the TencentCloud API request ID. An HTTP success does not mean Result.Success=true. The sample IDs, domain names, and authentication values are placeholders and must be replaced with actual values.
        /// </summary>
        /// <param name="req"><see cref="DeleteAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="DeleteAIGWCustomGuardrailPolicyResponse"/></returns>
        public Task<DeleteAIGWCustomGuardrailPolicyResponse> DeleteAIGWCustomGuardrailPolicy(DeleteAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<DeleteAIGWCustomGuardrailPolicyResponse>(req, "DeleteAIGWCustomGuardrailPolicy");
        }

        /// <summary>
        /// This API is used to first clean up the Route plugin projection of the policy, and then delete the policy and its bindings. If the cleanup fails, Result.Success=false is returned, and the policy is retained for retry after troubleshooting. The bound model, MCP, Agent, or audit engine service is not deleted. The gateway must meet the minimum version 3.9.6, and cngw-ai-custom-guardrail must be installed, enabled, and loaded. Creation, modification, and deletion require the gateway to be in a stable Running state. Policies cannot be modified during upgrade, rollback, or upgrade cancellation.
        /// 
        /// This product is cngw, and its version is 2023-04-18. Configure common parameters and signatures according to TencentCloud API specifications. In API Explorer, select the target environment. The sample request body contains only business parameters, and the Chinese diagnostic sample assumes the common parameter Language=zh-CN. All business fields in the response are located in Response.Result, and Response.RequestId is the TencentCloud API request ID. An HTTP success does not mean Result.Success=true. The sample IDs, domain names, and authentication values are placeholders and must be replaced with actual values.
        /// </summary>
        /// <param name="req"><see cref="DeleteAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="DeleteAIGWCustomGuardrailPolicyResponse"/></returns>
        public DeleteAIGWCustomGuardrailPolicyResponse DeleteAIGWCustomGuardrailPolicySync(DeleteAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<DeleteAIGWCustomGuardrailPolicyResponse>(req, "DeleteAIGWCustomGuardrailPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a custom model under a specified gateway instance.
        /// </summary>
        /// <param name="req"><see cref="DeleteAIGWLLMCustomModelRequest"/></param>
        /// <returns><see cref="DeleteAIGWLLMCustomModelResponse"/></returns>
        public Task<DeleteAIGWLLMCustomModelResponse> DeleteAIGWLLMCustomModel(DeleteAIGWLLMCustomModelRequest req)
        {
            return InternalRequestAsync<DeleteAIGWLLMCustomModelResponse>(req, "DeleteAIGWLLMCustomModel");
        }

        /// <summary>
        /// This API is used to delete a custom model under a specified gateway instance.
        /// </summary>
        /// <param name="req"><see cref="DeleteAIGWLLMCustomModelRequest"/></param>
        /// <returns><see cref="DeleteAIGWLLMCustomModelResponse"/></returns>
        public DeleteAIGWLLMCustomModelResponse DeleteAIGWLLMCustomModelSync(DeleteAIGWLLMCustomModelRequest req)
        {
            return InternalRequestAsync<DeleteAIGWLLMCustomModelResponse>(req, "DeleteAIGWLLMCustomModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete an AI gateway model access group.
        /// </summary>
        /// <param name="req"><see cref="DeleteAIGWMAGRequest"/></param>
        /// <returns><see cref="DeleteAIGWMAGResponse"/></returns>
        public Task<DeleteAIGWMAGResponse> DeleteAIGWMAG(DeleteAIGWMAGRequest req)
        {
            return InternalRequestAsync<DeleteAIGWMAGResponse>(req, "DeleteAIGWMAG");
        }

        /// <summary>
        /// This API is used to delete an AI gateway model access group.
        /// </summary>
        /// <param name="req"><see cref="DeleteAIGWMAGRequest"/></param>
        /// <returns><see cref="DeleteAIGWMAGResponse"/></returns>
        public DeleteAIGWMAGResponse DeleteAIGWMAGSync(DeleteAIGWMAGRequest req)
        {
            return InternalRequestAsync<DeleteAIGWMAGResponse>(req, "DeleteAIGWMAG")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete AI gateway quotas.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayAIQuotaRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayAIQuotaResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayAIQuotaResponse> DeleteCloudNativeAPIGatewayAIQuota(DeleteCloudNativeAPIGatewayAIQuotaRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayAIQuotaResponse>(req, "DeleteCloudNativeAPIGatewayAIQuota");
        }

        /// <summary>
        /// This API is used to delete AI gateway quotas.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayAIQuotaRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayAIQuotaResponse"/></returns>
        public DeleteCloudNativeAPIGatewayAIQuotaResponse DeleteCloudNativeAPIGatewayAIQuotaSync(DeleteCloudNativeAPIGatewayAIQuotaRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayAIQuotaResponse>(req, "DeleteCloudNativeAPIGatewayAIQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete the AI service source of a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayAIServiceSourceRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayAIServiceSourceResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayAIServiceSourceResponse> DeleteCloudNativeAPIGatewayAIServiceSource(DeleteCloudNativeAPIGatewayAIServiceSourceRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayAIServiceSourceResponse>(req, "DeleteCloudNativeAPIGatewayAIServiceSource");
        }

        /// <summary>
        /// This API is used to delete the AI service source of a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayAIServiceSourceRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayAIServiceSourceResponse"/></returns>
        public DeleteCloudNativeAPIGatewayAIServiceSourceResponse DeleteCloudNativeAPIGatewayAIServiceSourceSync(DeleteCloudNativeAPIGatewayAIServiceSourceRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayAIServiceSourceResponse>(req, "DeleteCloudNativeAPIGatewayAIServiceSource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete an AI gateway consumer. If the consumer is bound to a consumer group/key, unbind it first.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayConsumerResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayConsumerResponse> DeleteCloudNativeAPIGatewayConsumer(DeleteCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayConsumerResponse>(req, "DeleteCloudNativeAPIGatewayConsumer");
        }

        /// <summary>
        /// This API is used to delete an AI gateway consumer. If the consumer is bound to a consumer group/key, unbind it first.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayConsumerResponse"/></returns>
        public DeleteCloudNativeAPIGatewayConsumerResponse DeleteCloudNativeAPIGatewayConsumerSync(DeleteCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayConsumerResponse>(req, "DeleteCloudNativeAPIGatewayConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete an AI gateway consumer group.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayConsumerGroupResponse> DeleteCloudNativeAPIGatewayConsumerGroup(DeleteCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayConsumerGroupResponse>(req, "DeleteCloudNativeAPIGatewayConsumerGroup");
        }

        /// <summary>
        /// This API is used to delete an AI gateway consumer group.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public DeleteCloudNativeAPIGatewayConsumerGroupResponse DeleteCloudNativeAPIGatewayConsumerGroupSync(DeleteCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayConsumerGroupResponse>(req, "DeleteCloudNativeAPIGatewayConsumerGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete the access control of a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayIPRestrictionRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayIPRestrictionResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayIPRestrictionResponse> DeleteCloudNativeAPIGatewayIPRestriction(DeleteCloudNativeAPIGatewayIPRestrictionRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayIPRestrictionResponse>(req, "DeleteCloudNativeAPIGatewayIPRestriction");
        }

        /// <summary>
        /// This API is used to delete the access control of a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayIPRestrictionRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayIPRestrictionResponse"/></returns>
        public DeleteCloudNativeAPIGatewayIPRestrictionResponse DeleteCloudNativeAPIGatewayIPRestrictionSync(DeleteCloudNativeAPIGatewayIPRestrictionRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayIPRestrictionResponse>(req, "DeleteCloudNativeAPIGatewayIPRestriction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a model API cache policy.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayLLMCacheRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayLLMCacheResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayLLMCacheResponse> DeleteCloudNativeAPIGatewayLLMCache(DeleteCloudNativeAPIGatewayLLMCacheRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayLLMCacheResponse>(req, "DeleteCloudNativeAPIGatewayLLMCache");
        }

        /// <summary>
        /// This API is used to delete a model API cache policy.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayLLMCacheRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayLLMCacheResponse"/></returns>
        public DeleteCloudNativeAPIGatewayLLMCacheResponse DeleteCloudNativeAPIGatewayLLMCacheSync(DeleteCloudNativeAPIGatewayLLMCacheRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayLLMCacheResponse>(req, "DeleteCloudNativeAPIGatewayLLMCache")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete an LLM model API.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayLLMModelAPIResponse> DeleteCloudNativeAPIGatewayLLMModelAPI(DeleteCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayLLMModelAPIResponse>(req, "DeleteCloudNativeAPIGatewayLLMModelAPI");
        }

        /// <summary>
        /// This API is used to delete an LLM model API.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public DeleteCloudNativeAPIGatewayLLMModelAPIResponse DeleteCloudNativeAPIGatewayLLMModelAPISync(DeleteCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayLLMModelAPIResponse>(req, "DeleteCloudNativeAPIGatewayLLMModelAPI")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete the unit price configuration of an AI Gateway LLM model.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayLLMModelPriceRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayLLMModelPriceResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayLLMModelPriceResponse> DeleteCloudNativeAPIGatewayLLMModelPrice(DeleteCloudNativeAPIGatewayLLMModelPriceRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayLLMModelPriceResponse>(req, "DeleteCloudNativeAPIGatewayLLMModelPrice");
        }

        /// <summary>
        /// This API is used to delete the unit price configuration of an AI Gateway LLM model.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayLLMModelPriceRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayLLMModelPriceResponse"/></returns>
        public DeleteCloudNativeAPIGatewayLLMModelPriceResponse DeleteCloudNativeAPIGatewayLLMModelPriceSync(DeleteCloudNativeAPIGatewayLLMModelPriceRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayLLMModelPriceResponse>(req, "DeleteCloudNativeAPIGatewayLLMModelPrice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete an LLM model service. If the service is bound to a model API, you must unbind it first.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayLLMModelServiceResponse> DeleteCloudNativeAPIGatewayLLMModelService(DeleteCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayLLMModelServiceResponse>(req, "DeleteCloudNativeAPIGatewayLLMModelService");
        }

        /// <summary>
        /// This API is used to delete an LLM model service. If the service is bound to a model API, you must unbind it first.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public DeleteCloudNativeAPIGatewayLLMModelServiceResponse DeleteCloudNativeAPIGatewayLLMModelServiceSync(DeleteCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayLLMModelServiceResponse>(req, "DeleteCloudNativeAPIGatewayLLMModelService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain COS-related information before uploading a plugin.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayMCPRouteRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayMCPRouteResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayMCPRouteResponse> DeleteCloudNativeAPIGatewayMCPRoute(DeleteCloudNativeAPIGatewayMCPRouteRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayMCPRouteResponse>(req, "DeleteCloudNativeAPIGatewayMCPRoute");
        }

        /// <summary>
        /// This API is used to obtain COS-related information before uploading a plugin.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayMCPRouteRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayMCPRouteResponse"/></returns>
        public DeleteCloudNativeAPIGatewayMCPRouteResponse DeleteCloudNativeAPIGatewayMCPRouteSync(DeleteCloudNativeAPIGatewayMCPRouteRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayMCPRouteResponse>(req, "DeleteCloudNativeAPIGatewayMCPRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete an AI Gateway MCP service.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayMCPServerRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayMCPServerResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayMCPServerResponse> DeleteCloudNativeAPIGatewayMCPServer(DeleteCloudNativeAPIGatewayMCPServerRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayMCPServerResponse>(req, "DeleteCloudNativeAPIGatewayMCPServer");
        }

        /// <summary>
        /// This API is used to delete an AI Gateway MCP service.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayMCPServerRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayMCPServerResponse"/></returns>
        public DeleteCloudNativeAPIGatewayMCPServerResponse DeleteCloudNativeAPIGatewayMCPServerSync(DeleteCloudNativeAPIGatewayMCPServerRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayMCPServerResponse>(req, "DeleteCloudNativeAPIGatewayMCPServer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete an AI Gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayMCPToolRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayMCPToolResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayMCPToolResponse> DeleteCloudNativeAPIGatewayMCPTool(DeleteCloudNativeAPIGatewayMCPToolRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayMCPToolResponse>(req, "DeleteCloudNativeAPIGatewayMCPTool");
        }

        /// <summary>
        /// This API is used to delete an AI Gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayMCPToolRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayMCPToolResponse"/></returns>
        public DeleteCloudNativeAPIGatewayMCPToolResponse DeleteCloudNativeAPIGatewayMCPToolSync(DeleteCloudNativeAPIGatewayMCPToolRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayMCPToolResponse>(req, "DeleteCloudNativeAPIGatewayMCPTool")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify a cloud-native intelligent gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayMCPToolVersionRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayMCPToolVersionResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayMCPToolVersionResponse> DeleteCloudNativeAPIGatewayMCPToolVersion(DeleteCloudNativeAPIGatewayMCPToolVersionRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayMCPToolVersionResponse>(req, "DeleteCloudNativeAPIGatewayMCPToolVersion");
        }

        /// <summary>
        /// This API is used to modify a cloud-native intelligent gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayMCPToolVersionRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayMCPToolVersionResponse"/></returns>
        public DeleteCloudNativeAPIGatewayMCPToolVersionResponse DeleteCloudNativeAPIGatewayMCPToolVersionSync(DeleteCloudNativeAPIGatewayMCPToolVersionRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayMCPToolVersionResponse>(req, "DeleteCloudNativeAPIGatewayMCPToolVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a consumer key. If the key is bound, unbind it first.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewaySecretKeyResponse> DeleteCloudNativeAPIGatewaySecretKey(DeleteCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewaySecretKeyResponse>(req, "DeleteCloudNativeAPIGatewaySecretKey");
        }

        /// <summary>
        /// This API is used to delete a consumer key. If the key is bound, unbind it first.
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public DeleteCloudNativeAPIGatewaySecretKeyResponse DeleteCloudNativeAPIGatewaySecretKeySync(DeleteCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewaySecretKeyResponse>(req, "DeleteCloudNativeAPIGatewaySecretKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the configuration reference when creating or modifying a consumer group quota. It returns AllocatedQuota and optional SuggestedQuotaLimit by the same quota type and period, without reading actual usage, reserving quota, or blocking saving. If there is no valid quota ancestor, SuggestedQuotaLimit is omitted, indicating no upper-level quota constraint. The gateway must be version 3.9.8 or later, and the target group must be active and not the system ungrouped node.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWConsumerGroupAIQuotaAllocationRequest"/></param>
        /// <returns><see cref="DescribeAIGWConsumerGroupAIQuotaAllocationResponse"/></returns>
        public Task<DescribeAIGWConsumerGroupAIQuotaAllocationResponse> DescribeAIGWConsumerGroupAIQuotaAllocation(DescribeAIGWConsumerGroupAIQuotaAllocationRequest req)
        {
            return InternalRequestAsync<DescribeAIGWConsumerGroupAIQuotaAllocationResponse>(req, "DescribeAIGWConsumerGroupAIQuotaAllocation");
        }

        /// <summary>
        /// This API is used to query the configuration reference when creating or modifying a consumer group quota. It returns AllocatedQuota and optional SuggestedQuotaLimit by the same quota type and period, without reading actual usage, reserving quota, or blocking saving. If there is no valid quota ancestor, SuggestedQuotaLimit is omitted, indicating no upper-level quota constraint. The gateway must be version 3.9.8 or later, and the target group must be active and not the system ungrouped node.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWConsumerGroupAIQuotaAllocationRequest"/></param>
        /// <returns><see cref="DescribeAIGWConsumerGroupAIQuotaAllocationResponse"/></returns>
        public DescribeAIGWConsumerGroupAIQuotaAllocationResponse DescribeAIGWConsumerGroupAIQuotaAllocationSync(DescribeAIGWConsumerGroupAIQuotaAllocationRequest req)
        {
            return InternalRequestAsync<DescribeAIGWConsumerGroupAIQuotaAllocationResponse>(req, "DescribeAIGWConsumerGroupAIQuotaAllocation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query actual quota rules, usage, and alarms based on the relationship between the current group and its ancestors or descendant groups and direct members. It returns both enabled and disabled rules, does not fill zero for resources without rules, and does not return DefaultPolicy. Filtering is performed before pagination, and alarm statistics cover the full relationship scope. For both custom and synced organizations, the scope is determined by all parent edges and all member affiliations, without filtering by IsPrimary, and duplicate resources are deduplicated. The gateway version must be 3.9.8 or later, and rules can be read for invalid groups.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWConsumerGroupAIQuotaListRequest"/></param>
        /// <returns><see cref="DescribeAIGWConsumerGroupAIQuotaListResponse"/></returns>
        public Task<DescribeAIGWConsumerGroupAIQuotaListResponse> DescribeAIGWConsumerGroupAIQuotaList(DescribeAIGWConsumerGroupAIQuotaListRequest req)
        {
            return InternalRequestAsync<DescribeAIGWConsumerGroupAIQuotaListResponse>(req, "DescribeAIGWConsumerGroupAIQuotaList");
        }

        /// <summary>
        /// This API is used to query actual quota rules, usage, and alarms based on the relationship between the current group and its ancestors or descendant groups and direct members. It returns both enabled and disabled rules, does not fill zero for resources without rules, and does not return DefaultPolicy. Filtering is performed before pagination, and alarm statistics cover the full relationship scope. For both custom and synced organizations, the scope is determined by all parent edges and all member affiliations, without filtering by IsPrimary, and duplicate resources are deduplicated. The gateway version must be 3.9.8 or later, and rules can be read for invalid groups.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWConsumerGroupAIQuotaListRequest"/></param>
        /// <returns><see cref="DescribeAIGWConsumerGroupAIQuotaListResponse"/></returns>
        public DescribeAIGWConsumerGroupAIQuotaListResponse DescribeAIGWConsumerGroupAIQuotaListSync(DescribeAIGWConsumerGroupAIQuotaListRequest req)
        {
            return InternalRequestAsync<DescribeAIGWConsumerGroupAIQuotaListResponse>(req, "DescribeAIGWConsumerGroupAIQuotaList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to paginate query binding candidates and Route occupancy by a business resource type. When editing a policy, pass PolicyId to exclude its own occupancy. When selecting, check both Supported and Occupied. Currently blocked Dify/Custom Agent and Legacy SSE MCP do not enter the bindable list. Use ResourceId instead of RouteIds when creating a policy.
        /// 
        /// This product is cngw, and its version is 2023-04-18. Configure common parameters and signatures according to TencentCloud API specifications. In API Explorer, select the target environment. The sample request body contains only business parameters, and the Chinese diagnostic sample assumes the common parameter Language=zh-CN. All business fields in the response are located in Response.Result, and Response.RequestId is the TencentCloud API request ID. An HTTP success does not mean Result.Success=true. The sample IDs, domain names, and authentication values are placeholders and must be replaced with actual values.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailBindableResourcesRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailBindableResourcesResponse"/></returns>
        public Task<DescribeAIGWCustomGuardrailBindableResourcesResponse> DescribeAIGWCustomGuardrailBindableResources(DescribeAIGWCustomGuardrailBindableResourcesRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailBindableResourcesResponse>(req, "DescribeAIGWCustomGuardrailBindableResources");
        }

        /// <summary>
        /// This API is used to paginate query binding candidates and Route occupancy by a business resource type. When editing a policy, pass PolicyId to exclude its own occupancy. When selecting, check both Supported and Occupied. Currently blocked Dify/Custom Agent and Legacy SSE MCP do not enter the bindable list. Use ResourceId instead of RouteIds when creating a policy.
        /// 
        /// This product is cngw, and its version is 2023-04-18. Configure common parameters and signatures according to TencentCloud API specifications. In API Explorer, select the target environment. The sample request body contains only business parameters, and the Chinese diagnostic sample assumes the common parameter Language=zh-CN. All business fields in the response are located in Response.Result, and Response.RequestId is the TencentCloud API request ID. An HTTP success does not mean Result.Success=true. The sample IDs, domain names, and authentication values are placeholders and must be replaced with actual values.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailBindableResourcesRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailBindableResourcesResponse"/></returns>
        public DescribeAIGWCustomGuardrailBindableResourcesResponse DescribeAIGWCustomGuardrailBindableResourcesSync(DescribeAIGWCustomGuardrailBindableResourcesRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailBindableResourcesResponse>(req, "DescribeAIGWCustomGuardrailBindableResources")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the protocol categories, business resource types, review directions, and limits supported by the current control plane. It validates the gateway version and plugin availability. Limits describe capabilities and are neither fields configurable when creating/modifying policies, nor the real-time status of individual data plane instances.
        /// 
        /// This product is cngw, and its version is 2023-04-18. Configure common parameters and signatures according to TencentCloud API specifications. In API Explorer, select the target environment. The sample request body contains only business parameters, and the Chinese diagnostic sample assumes the common parameter Language=zh-CN. All business fields in the response are located in Response.Result, and Response.RequestId is the TencentCloud API request ID. An HTTP success does not mean Result.Success=true. The sample IDs, domain names, and authentication values are placeholders and must be replaced with actual values.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailCapabilitiesRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailCapabilitiesResponse"/></returns>
        public Task<DescribeAIGWCustomGuardrailCapabilitiesResponse> DescribeAIGWCustomGuardrailCapabilities(DescribeAIGWCustomGuardrailCapabilitiesRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailCapabilitiesResponse>(req, "DescribeAIGWCustomGuardrailCapabilities");
        }

        /// <summary>
        /// This API is used to query the protocol categories, business resource types, review directions, and limits supported by the current control plane. It validates the gateway version and plugin availability. Limits describe capabilities and are neither fields configurable when creating/modifying policies, nor the real-time status of individual data plane instances.
        /// 
        /// This product is cngw, and its version is 2023-04-18. Configure common parameters and signatures according to TencentCloud API specifications. In API Explorer, select the target environment. The sample request body contains only business parameters, and the Chinese diagnostic sample assumes the common parameter Language=zh-CN. All business fields in the response are located in Response.Result, and Response.RequestId is the TencentCloud API request ID. An HTTP success does not mean Result.Success=true. The sample IDs, domain names, and authentication values are placeholders and must be replaced with actual values.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailCapabilitiesRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailCapabilitiesResponse"/></returns>
        public DescribeAIGWCustomGuardrailCapabilitiesResponse DescribeAIGWCustomGuardrailCapabilitiesSync(DescribeAIGWCustomGuardrailCapabilitiesRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailCapabilitiesResponse>(req, "DescribeAIGWCustomGuardrailCapabilities")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query audit records by pagination from the CLS topic corresponding to the gateway RuntimeEventLog. Log delivery must be enabled before calling this API. Records are returned in reverse chronological order. The query time input parameter is in Unix seconds, and the record Timestamp is in Unix milliseconds. Multiple audit records may exist for the same streaming service request. This query does not have the 1000-record truncation limit of the export API. Use Offset/Limit for pagination.
        /// 
        /// This product is cngw, and its version is 2023-04-18. Configure common parameters and signatures according to TencentCloud API specifications. In API Explorer, select the target environment. The sample request body contains only business parameters, and the Chinese diagnostic sample assumes the common parameter Language=zh-CN. All business fields in the response are located in Response.Result, and Response.RequestId is the TencentCloud API request ID. An HTTP success does not mean Result.Success=true. The sample IDs, domain names, and authentication values are placeholders and must be replaced with actual values.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailHitsRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailHitsResponse"/></returns>
        public Task<DescribeAIGWCustomGuardrailHitsResponse> DescribeAIGWCustomGuardrailHits(DescribeAIGWCustomGuardrailHitsRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailHitsResponse>(req, "DescribeAIGWCustomGuardrailHits");
        }

        /// <summary>
        /// This API is used to query audit records by pagination from the CLS topic corresponding to the gateway RuntimeEventLog. Log delivery must be enabled before calling this API. Records are returned in reverse chronological order. The query time input parameter is in Unix seconds, and the record Timestamp is in Unix milliseconds. Multiple audit records may exist for the same streaming service request. This query does not have the 1000-record truncation limit of the export API. Use Offset/Limit for pagination.
        /// 
        /// This product is cngw, and its version is 2023-04-18. Configure common parameters and signatures according to TencentCloud API specifications. In API Explorer, select the target environment. The sample request body contains only business parameters, and the Chinese diagnostic sample assumes the common parameter Language=zh-CN. All business fields in the response are located in Response.Result, and Response.RequestId is the TencentCloud API request ID. An HTTP success does not mean Result.Success=true. The sample IDs, domain names, and authentication values are placeholders and must be replaced with actual values.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailHitsRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailHitsResponse"/></returns>
        public DescribeAIGWCustomGuardrailHitsResponse DescribeAIGWCustomGuardrailHitsSync(DescribeAIGWCustomGuardrailHitsRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailHitsResponse>(req, "DescribeAIGWCustomGuardrailHits")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query existing policies, desensitized authentication configurations, resource bindings, and configuration synchronization status. Result itself is the policy object, not Result.Policy. The secret key is not returned in plaintext. Omit ApiKey when editing to keep it unchanged.
        /// 
        /// This product is cngw, and its version is 2023-04-18. Configure common parameters and signatures according to TencentCloud API specifications. In API Explorer, select the target environment. The sample request body contains only business parameters, and the Chinese diagnostic sample assumes the common parameter Language=zh-CN. All business fields in the response are located in Response.Result, and Response.RequestId is the TencentCloud API request ID. An HTTP success does not mean Result.Success=true. The sample IDs, domain names, and authentication values are placeholders and must be replaced with actual values.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailPolicyResponse"/></returns>
        public Task<DescribeAIGWCustomGuardrailPolicyResponse> DescribeAIGWCustomGuardrailPolicy(DescribeAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailPolicyResponse>(req, "DescribeAIGWCustomGuardrailPolicy");
        }

        /// <summary>
        /// This API is used to query existing policies, desensitized authentication configurations, resource bindings, and configuration synchronization status. Result itself is the policy object, not Result.Policy. The secret key is not returned in plaintext. Omit ApiKey when editing to keep it unchanged.
        /// 
        /// This product is cngw, and its version is 2023-04-18. Configure common parameters and signatures according to TencentCloud API specifications. In API Explorer, select the target environment. The sample request body contains only business parameters, and the Chinese diagnostic sample assumes the common parameter Language=zh-CN. All business fields in the response are located in Response.Result, and Response.RequestId is the TencentCloud API request ID. An HTTP success does not mean Result.Success=true. The sample IDs, domain names, and authentication values are placeholders and must be replaced with actual values.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailPolicyResponse"/></returns>
        public DescribeAIGWCustomGuardrailPolicyResponse DescribeAIGWCustomGuardrailPolicySync(DescribeAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailPolicyResponse>(req, "DescribeAIGWCustomGuardrailPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query policies by gateway with pagination. Limit is required and ranges from 1 to 100. Offset defaults to 0. Search by name/description and filter by configuration are supported. Multiple values within the same filter item are evaluated with OR, while different filter items are evaluated with AND. Result.DataList is the policy array.
        /// 
        /// This product is cngw, and its version is 2023-04-18. Configure common parameters and signatures according to TencentCloud API specifications. In API Explorer, select the target environment. The sample request body contains only business parameters, and the Chinese diagnostic sample assumes the common parameter Language=zh-CN. All business fields in the response are located in Response.Result, and Response.RequestId is the TencentCloud API request ID. An HTTP success does not mean Result.Success=true. The sample IDs, domain names, and authentication values are placeholders and must be replaced with actual values.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailPolicyListRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailPolicyListResponse"/></returns>
        public Task<DescribeAIGWCustomGuardrailPolicyListResponse> DescribeAIGWCustomGuardrailPolicyList(DescribeAIGWCustomGuardrailPolicyListRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailPolicyListResponse>(req, "DescribeAIGWCustomGuardrailPolicyList");
        }

        /// <summary>
        /// This API is used to query policies by gateway with pagination. Limit is required and ranges from 1 to 100. Offset defaults to 0. Search by name/description and filter by configuration are supported. Multiple values within the same filter item are evaluated with OR, while different filter items are evaluated with AND. Result.DataList is the policy array.
        /// 
        /// This product is cngw, and its version is 2023-04-18. Configure common parameters and signatures according to TencentCloud API specifications. In API Explorer, select the target environment. The sample request body contains only business parameters, and the Chinese diagnostic sample assumes the common parameter Language=zh-CN. All business fields in the response are located in Response.Result, and Response.RequestId is the TencentCloud API request ID. An HTTP success does not mean Result.Success=true. The sample IDs, domain names, and authentication values are placeholders and must be replaced with actual values.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailPolicyListRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailPolicyListResponse"/></returns>
        public DescribeAIGWCustomGuardrailPolicyListResponse DescribeAIGWCustomGuardrailPolicyListSync(DescribeAIGWCustomGuardrailPolicyListRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailPolicyListResponse>(req, "DescribeAIGWCustomGuardrailPolicyList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the IP allowlist or blocklist configuration of a specified model API. If configured, it returns the enablement status, list type, and address list.
        /// 
        /// In control plane versions that support empty list responses, if no IP allowlist or blocklist is configured or the gateway does not support this capability, Enable=false and AddressList=[] are returned, and RestrictionType is omitted.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWLLMModelAPIIPRestrictionRequest"/></param>
        /// <returns><see cref="DescribeAIGWLLMModelAPIIPRestrictionResponse"/></returns>
        public Task<DescribeAIGWLLMModelAPIIPRestrictionResponse> DescribeAIGWLLMModelAPIIPRestriction(DescribeAIGWLLMModelAPIIPRestrictionRequest req)
        {
            return InternalRequestAsync<DescribeAIGWLLMModelAPIIPRestrictionResponse>(req, "DescribeAIGWLLMModelAPIIPRestriction");
        }

        /// <summary>
        /// This API is used to query the IP allowlist or blocklist configuration of a specified model API. If configured, it returns the enablement status, list type, and address list.
        /// 
        /// In control plane versions that support empty list responses, if no IP allowlist or blocklist is configured or the gateway does not support this capability, Enable=false and AddressList=[] are returned, and RestrictionType is omitted.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWLLMModelAPIIPRestrictionRequest"/></param>
        /// <returns><see cref="DescribeAIGWLLMModelAPIIPRestrictionResponse"/></returns>
        public DescribeAIGWLLMModelAPIIPRestrictionResponse DescribeAIGWLLMModelAPIIPRestrictionSync(DescribeAIGWLLMModelAPIIPRestrictionRequest req)
        {
            return InternalRequestAsync<DescribeAIGWLLMModelAPIIPRestrictionResponse>(req, "DescribeAIGWLLMModelAPIIPRestriction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the billing catalog of enabled multimodal models compatible with the current engine, for selecting models, pricing units, and fixed billing items.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWLLMModelBillingCatalogsRequest"/></param>
        /// <returns><see cref="DescribeAIGWLLMModelBillingCatalogsResponse"/></returns>
        public Task<DescribeAIGWLLMModelBillingCatalogsResponse> DescribeAIGWLLMModelBillingCatalogs(DescribeAIGWLLMModelBillingCatalogsRequest req)
        {
            return InternalRequestAsync<DescribeAIGWLLMModelBillingCatalogsResponse>(req, "DescribeAIGWLLMModelBillingCatalogs");
        }

        /// <summary>
        /// This API is used to query the billing catalog of enabled multimodal models compatible with the current engine, for selecting models, pricing units, and fixed billing items.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWLLMModelBillingCatalogsRequest"/></param>
        /// <returns><see cref="DescribeAIGWLLMModelBillingCatalogsResponse"/></returns>
        public DescribeAIGWLLMModelBillingCatalogsResponse DescribeAIGWLLMModelBillingCatalogsSync(DescribeAIGWLLMModelBillingCatalogsRequest req)
        {
            return InternalRequestAsync<DescribeAIGWLLMModelBillingCatalogsResponse>(req, "DescribeAIGWLLMModelBillingCatalogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the details of a model access group.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWMAGRequest"/></param>
        /// <returns><see cref="DescribeAIGWMAGResponse"/></returns>
        public Task<DescribeAIGWMAGResponse> DescribeAIGWMAG(DescribeAIGWMAGRequest req)
        {
            return InternalRequestAsync<DescribeAIGWMAGResponse>(req, "DescribeAIGWMAG");
        }

        /// <summary>
        /// This API is used to query the details of a model access group.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWMAGRequest"/></param>
        /// <returns><see cref="DescribeAIGWMAGResponse"/></returns>
        public DescribeAIGWMAGResponse DescribeAIGWMAGSync(DescribeAIGWMAGRequest req)
        {
            return InternalRequestAsync<DescribeAIGWMAGResponse>(req, "DescribeAIGWMAG")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of model access groups.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWMAGListRequest"/></param>
        /// <returns><see cref="DescribeAIGWMAGListResponse"/></returns>
        public Task<DescribeAIGWMAGListResponse> DescribeAIGWMAGList(DescribeAIGWMAGListRequest req)
        {
            return InternalRequestAsync<DescribeAIGWMAGListResponse>(req, "DescribeAIGWMAGList");
        }

        /// <summary>
        /// This API is used to query the list of model access groups.
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWMAGListRequest"/></param>
        /// <returns><see cref="DescribeAIGWMAGListResponse"/></returns>
        public DescribeAIGWMAGListResponse DescribeAIGWMAGListSync(DescribeAIGWMAGListRequest req)
        {
            return InternalRequestAsync<DescribeAIGWMAGListResponse>(req, "DescribeAIGWMAGList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the service and route list of a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="DescribeCNGWServicesWithRoutesRequest"/></param>
        /// <returns><see cref="DescribeCNGWServicesWithRoutesResponse"/></returns>
        public Task<DescribeCNGWServicesWithRoutesResponse> DescribeCNGWServicesWithRoutes(DescribeCNGWServicesWithRoutesRequest req)
        {
            return InternalRequestAsync<DescribeCNGWServicesWithRoutesResponse>(req, "DescribeCNGWServicesWithRoutes");
        }

        /// <summary>
        /// This API is used to query the service and route list of a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="DescribeCNGWServicesWithRoutesRequest"/></param>
        /// <returns><see cref="DescribeCNGWServicesWithRoutesResponse"/></returns>
        public DescribeCNGWServicesWithRoutesResponse DescribeCNGWServicesWithRoutesSync(DescribeCNGWServicesWithRoutesRequest req)
        {
            return InternalRequestAsync<DescribeCNGWServicesWithRoutesResponse>(req, "DescribeCNGWServicesWithRoutes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query AI gateway quotas.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayAIQuotaRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayAIQuotaResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayAIQuotaResponse> DescribeCloudNativeAPIGatewayAIQuota(DescribeCloudNativeAPIGatewayAIQuotaRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayAIQuotaResponse>(req, "DescribeCloudNativeAPIGatewayAIQuota");
        }

        /// <summary>
        /// This API is used to query AI gateway quotas.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayAIQuotaRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayAIQuotaResponse"/></returns>
        public DescribeCloudNativeAPIGatewayAIQuotaResponse DescribeCloudNativeAPIGatewayAIQuotaSync(DescribeCloudNativeAPIGatewayAIQuotaRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayAIQuotaResponse>(req, "DescribeCloudNativeAPIGatewayAIQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the AI quota configuration list.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayAIQuotaListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayAIQuotaListResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayAIQuotaListResponse> DescribeCloudNativeAPIGatewayAIQuotaList(DescribeCloudNativeAPIGatewayAIQuotaListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayAIQuotaListResponse>(req, "DescribeCloudNativeAPIGatewayAIQuotaList");
        }

        /// <summary>
        /// This API is used to query the AI quota configuration list.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayAIQuotaListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayAIQuotaListResponse"/></returns>
        public DescribeCloudNativeAPIGatewayAIQuotaListResponse DescribeCloudNativeAPIGatewayAIQuotaListSync(DescribeCloudNativeAPIGatewayAIQuotaListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayAIQuotaListResponse>(req, "DescribeCloudNativeAPIGatewayAIQuotaList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the AI service source of a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayAIServiceSourceListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayAIServiceSourceListResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayAIServiceSourceListResponse> DescribeCloudNativeAPIGatewayAIServiceSourceList(DescribeCloudNativeAPIGatewayAIServiceSourceListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayAIServiceSourceListResponse>(req, "DescribeCloudNativeAPIGatewayAIServiceSourceList");
        }

        /// <summary>
        /// This API is used to query the AI service source of a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayAIServiceSourceListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayAIServiceSourceListResponse"/></returns>
        public DescribeCloudNativeAPIGatewayAIServiceSourceListResponse DescribeCloudNativeAPIGatewayAIServiceSourceListSync(DescribeCloudNativeAPIGatewayAIServiceSourceListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayAIServiceSourceListResponse>(req, "DescribeCloudNativeAPIGatewayAIServiceSourceList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the details of a cloud-native consumer.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayConsumerResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayConsumerResponse> DescribeCloudNativeAPIGatewayConsumer(DescribeCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayConsumerResponse>(req, "DescribeCloudNativeAPIGatewayConsumer");
        }

        /// <summary>
        /// This API is used to query the details of a cloud-native consumer.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayConsumerResponse"/></returns>
        public DescribeCloudNativeAPIGatewayConsumerResponse DescribeCloudNativeAPIGatewayConsumerSync(DescribeCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayConsumerResponse>(req, "DescribeCloudNativeAPIGatewayConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the details of a consumer group.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayConsumerGroupResponse> DescribeCloudNativeAPIGatewayConsumerGroup(DescribeCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayConsumerGroupResponse>(req, "DescribeCloudNativeAPIGatewayConsumerGroup");
        }

        /// <summary>
        /// This API is used to query the details of a consumer group.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public DescribeCloudNativeAPIGatewayConsumerGroupResponse DescribeCloudNativeAPIGatewayConsumerGroupSync(DescribeCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayConsumerGroupResponse>(req, "DescribeCloudNativeAPIGatewayConsumerGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the access control of a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayIPRestrictionRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayIPRestrictionResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayIPRestrictionResponse> DescribeCloudNativeAPIGatewayIPRestriction(DescribeCloudNativeAPIGatewayIPRestrictionRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayIPRestrictionResponse>(req, "DescribeCloudNativeAPIGatewayIPRestriction");
        }

        /// <summary>
        /// This API is used to query the access control of a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayIPRestrictionRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayIPRestrictionResponse"/></returns>
        public DescribeCloudNativeAPIGatewayIPRestrictionResponse DescribeCloudNativeAPIGatewayIPRestrictionSync(DescribeCloudNativeAPIGatewayIPRestrictionRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayIPRestrictionResponse>(req, "DescribeCloudNativeAPIGatewayIPRestriction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the cache policy of a model API.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMCacheRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMCacheResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayLLMCacheResponse> DescribeCloudNativeAPIGatewayLLMCache(DescribeCloudNativeAPIGatewayLLMCacheRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMCacheResponse>(req, "DescribeCloudNativeAPIGatewayLLMCache");
        }

        /// <summary>
        /// This API is used to query the cache policy of a model API.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMCacheRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMCacheResponse"/></returns>
        public DescribeCloudNativeAPIGatewayLLMCacheResponse DescribeCloudNativeAPIGatewayLLMCacheSync(DescribeCloudNativeAPIGatewayLLMCacheRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMCacheResponse>(req, "DescribeCloudNativeAPIGatewayLLMCache")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the model API cache policy list by page.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMCacheListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMCacheListResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayLLMCacheListResponse> DescribeCloudNativeAPIGatewayLLMCacheList(DescribeCloudNativeAPIGatewayLLMCacheListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMCacheListResponse>(req, "DescribeCloudNativeAPIGatewayLLMCacheList");
        }

        /// <summary>
        /// This API is used to query the model API cache policy list by page.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMCacheListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMCacheListResponse"/></returns>
        public DescribeCloudNativeAPIGatewayLLMCacheListResponse DescribeCloudNativeAPIGatewayLLMCacheListSync(DescribeCloudNativeAPIGatewayLLMCacheListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMCacheListResponse>(req, "DescribeCloudNativeAPIGatewayLLMCacheList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the summary of cache policy configurations for model APIs.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMCacheOverviewRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMCacheOverviewResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayLLMCacheOverviewResponse> DescribeCloudNativeAPIGatewayLLMCacheOverview(DescribeCloudNativeAPIGatewayLLMCacheOverviewRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMCacheOverviewResponse>(req, "DescribeCloudNativeAPIGatewayLLMCacheOverview");
        }

        /// <summary>
        /// This API is used to query the summary of cache policy configurations for model APIs.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMCacheOverviewRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMCacheOverviewResponse"/></returns>
        public DescribeCloudNativeAPIGatewayLLMCacheOverviewResponse DescribeCloudNativeAPIGatewayLLMCacheOverviewSync(DescribeCloudNativeAPIGatewayLLMCacheOverviewRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMCacheOverviewResponse>(req, "DescribeCloudNativeAPIGatewayLLMCacheOverview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the details of a single LLM model API.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayLLMModelAPIResponse> DescribeCloudNativeAPIGatewayLLMModelAPI(DescribeCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelAPIResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelAPI");
        }

        /// <summary>
        /// This API is used to query the details of a single LLM model API.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public DescribeCloudNativeAPIGatewayLLMModelAPIResponse DescribeCloudNativeAPIGatewayLLMModelAPISync(DescribeCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelAPIResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelAPI")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of all LLM model APIs under a specified gateway instance. It supports fuzzy search by name keyword, filtering by filter, and paginated queries. For binding scenarios, you can filter the model APIs that can be bound by using the ConsumerGroupId and UseToBind parameters.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIsRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIsResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayLLMModelAPIsResponse> DescribeCloudNativeAPIGatewayLLMModelAPIs(DescribeCloudNativeAPIGatewayLLMModelAPIsRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelAPIsResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelAPIs");
        }

        /// <summary>
        /// This API is used to query the list of all LLM model APIs under a specified gateway instance. It supports fuzzy search by name keyword, filtering by filter, and paginated queries. For binding scenarios, you can filter the model APIs that can be bound by using the ConsumerGroupId and UseToBind parameters.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIsRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIsResponse"/></returns>
        public DescribeCloudNativeAPIGatewayLLMModelAPIsResponse DescribeCloudNativeAPIGatewayLLMModelAPIsSync(DescribeCloudNativeAPIGatewayLLMModelAPIsRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelAPIsResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelAPIs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the unit price list of AI Gateway LLM models.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelPriceListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelPriceListResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayLLMModelPriceListResponse> DescribeCloudNativeAPIGatewayLLMModelPriceList(DescribeCloudNativeAPIGatewayLLMModelPriceListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelPriceListResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelPriceList");
        }

        /// <summary>
        /// This API is used to query the unit price list of AI Gateway LLM models.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelPriceListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelPriceListResponse"/></returns>
        public DescribeCloudNativeAPIGatewayLLMModelPriceListResponse DescribeCloudNativeAPIGatewayLLMModelPriceListSync(DescribeCloudNativeAPIGatewayLLMModelPriceListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelPriceListResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelPriceList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the details of a single LLM ModelService.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayLLMModelServiceResponse> DescribeCloudNativeAPIGatewayLLMModelService(DescribeCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelServiceResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelService");
        }

        /// <summary>
        /// This API is used to query the details of a single LLM ModelService.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public DescribeCloudNativeAPIGatewayLLMModelServiceResponse DescribeCloudNativeAPIGatewayLLMModelServiceSync(DescribeCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelServiceResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of LLM ModelServices.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelServicesRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelServicesResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayLLMModelServicesResponse> DescribeCloudNativeAPIGatewayLLMModelServices(DescribeCloudNativeAPIGatewayLLMModelServicesRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelServicesResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelServices");
        }

        /// <summary>
        /// This API is used to query the list of LLM ModelServices.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelServicesRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelServicesResponse"/></returns>
        public DescribeCloudNativeAPIGatewayLLMModelServicesResponse DescribeCloudNativeAPIGatewayLLMModelServicesSync(DescribeCloudNativeAPIGatewayLLMModelServicesRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelServicesResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelServices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query AI gateway Token consumption statistics (consumer spending data).
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMTokenUsageListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMTokenUsageListResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayLLMTokenUsageListResponse> DescribeCloudNativeAPIGatewayLLMTokenUsageList(DescribeCloudNativeAPIGatewayLLMTokenUsageListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMTokenUsageListResponse>(req, "DescribeCloudNativeAPIGatewayLLMTokenUsageList");
        }

        /// <summary>
        /// This API is used to query AI gateway Token consumption statistics (consumer spending data).
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMTokenUsageListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMTokenUsageListResponse"/></returns>
        public DescribeCloudNativeAPIGatewayLLMTokenUsageListResponse DescribeCloudNativeAPIGatewayLLMTokenUsageListSync(DescribeCloudNativeAPIGatewayLLMTokenUsageListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMTokenUsageListResponse>(req, "DescribeCloudNativeAPIGatewayLLMTokenUsageList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query AI gateway Token consumption statistics, including consumer spending data.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMTokenUsageStatisticsRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMTokenUsageStatisticsResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayLLMTokenUsageStatisticsResponse> DescribeCloudNativeAPIGatewayLLMTokenUsageStatistics(DescribeCloudNativeAPIGatewayLLMTokenUsageStatisticsRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMTokenUsageStatisticsResponse>(req, "DescribeCloudNativeAPIGatewayLLMTokenUsageStatistics");
        }

        /// <summary>
        /// This API is used to query AI gateway Token consumption statistics, including consumer spending data.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMTokenUsageStatisticsRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMTokenUsageStatisticsResponse"/></returns>
        public DescribeCloudNativeAPIGatewayLLMTokenUsageStatisticsResponse DescribeCloudNativeAPIGatewayLLMTokenUsageStatisticsSync(DescribeCloudNativeAPIGatewayLLMTokenUsageStatisticsRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMTokenUsageStatisticsResponse>(req, "DescribeCloudNativeAPIGatewayLLMTokenUsageStatistics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain COS-related information before uploading a plugin.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPRouteListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPRouteListResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayMCPRouteListResponse> DescribeCloudNativeAPIGatewayMCPRouteList(DescribeCloudNativeAPIGatewayMCPRouteListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPRouteListResponse>(req, "DescribeCloudNativeAPIGatewayMCPRouteList");
        }

        /// <summary>
        /// This API is used to obtain COS-related information before uploading a plugin.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPRouteListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPRouteListResponse"/></returns>
        public DescribeCloudNativeAPIGatewayMCPRouteListResponse DescribeCloudNativeAPIGatewayMCPRouteListSync(DescribeCloudNativeAPIGatewayMCPRouteListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPRouteListResponse>(req, "DescribeCloudNativeAPIGatewayMCPRouteList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query AI Gateway MCP service information.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPServerRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPServerResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayMCPServerResponse> DescribeCloudNativeAPIGatewayMCPServer(DescribeCloudNativeAPIGatewayMCPServerRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPServerResponse>(req, "DescribeCloudNativeAPIGatewayMCPServer");
        }

        /// <summary>
        /// This API is used to query AI Gateway MCP service information.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPServerRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPServerResponse"/></returns>
        public DescribeCloudNativeAPIGatewayMCPServerResponse DescribeCloudNativeAPIGatewayMCPServerSync(DescribeCloudNativeAPIGatewayMCPServerRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPServerResponse>(req, "DescribeCloudNativeAPIGatewayMCPServer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to view the MCP Server ACL.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPServerACLRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPServerACLResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayMCPServerACLResponse> DescribeCloudNativeAPIGatewayMCPServerACL(DescribeCloudNativeAPIGatewayMCPServerACLRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPServerACLResponse>(req, "DescribeCloudNativeAPIGatewayMCPServerACL");
        }

        /// <summary>
        /// This API is used to view the MCP Server ACL.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPServerACLRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPServerACLResponse"/></returns>
        public DescribeCloudNativeAPIGatewayMCPServerACLResponse DescribeCloudNativeAPIGatewayMCPServerACLSync(DescribeCloudNativeAPIGatewayMCPServerACLRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPServerACLResponse>(req, "DescribeCloudNativeAPIGatewayMCPServerACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the authentication configuration of the MCP Server.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPServerAuthRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPServerAuthResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayMCPServerAuthResponse> DescribeCloudNativeAPIGatewayMCPServerAuth(DescribeCloudNativeAPIGatewayMCPServerAuthRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPServerAuthResponse>(req, "DescribeCloudNativeAPIGatewayMCPServerAuth");
        }

        /// <summary>
        /// This API is used to query the authentication configuration of the MCP Server.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPServerAuthRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPServerAuthResponse"/></returns>
        public DescribeCloudNativeAPIGatewayMCPServerAuthResponse DescribeCloudNativeAPIGatewayMCPServerAuthSync(DescribeCloudNativeAPIGatewayMCPServerAuthRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPServerAuthResponse>(req, "DescribeCloudNativeAPIGatewayMCPServerAuth")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the MCP service list in AI Gateway.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPServerListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPServerListResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayMCPServerListResponse> DescribeCloudNativeAPIGatewayMCPServerList(DescribeCloudNativeAPIGatewayMCPServerListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPServerListResponse>(req, "DescribeCloudNativeAPIGatewayMCPServerList");
        }

        /// <summary>
        /// This API is used to query the MCP service list in AI Gateway.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPServerListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPServerListResponse"/></returns>
        public DescribeCloudNativeAPIGatewayMCPServerListResponse DescribeCloudNativeAPIGatewayMCPServerListSync(DescribeCloudNativeAPIGatewayMCPServerListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPServerListResponse>(req, "DescribeCloudNativeAPIGatewayMCPServerList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to view an AI Gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPToolRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPToolResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayMCPToolResponse> DescribeCloudNativeAPIGatewayMCPTool(DescribeCloudNativeAPIGatewayMCPToolRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPToolResponse>(req, "DescribeCloudNativeAPIGatewayMCPTool");
        }

        /// <summary>
        /// This API is used to view an AI Gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPToolRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPToolResponse"/></returns>
        public DescribeCloudNativeAPIGatewayMCPToolResponse DescribeCloudNativeAPIGatewayMCPToolSync(DescribeCloudNativeAPIGatewayMCPToolRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPToolResponse>(req, "DescribeCloudNativeAPIGatewayMCPTool")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the ACL status overview of all tools under a cloud-native gateway MCP Server (including the Server ACLType echo).
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPToolACLListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPToolACLListResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayMCPToolACLListResponse> DescribeCloudNativeAPIGatewayMCPToolACLList(DescribeCloudNativeAPIGatewayMCPToolACLListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPToolACLListResponse>(req, "DescribeCloudNativeAPIGatewayMCPToolACLList");
        }

        /// <summary>
        /// This API is used to query the ACL status overview of all tools under a cloud-native gateway MCP Server (including the Server ACLType echo).
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPToolACLListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPToolACLListResponse"/></returns>
        public DescribeCloudNativeAPIGatewayMCPToolACLListResponse DescribeCloudNativeAPIGatewayMCPToolACLListSync(DescribeCloudNativeAPIGatewayMCPToolACLListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPToolACLListResponse>(req, "DescribeCloudNativeAPIGatewayMCPToolACLList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the progress of a batch import task for MCP Tools.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPToolImportTaskRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPToolImportTaskResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayMCPToolImportTaskResponse> DescribeCloudNativeAPIGatewayMCPToolImportTask(DescribeCloudNativeAPIGatewayMCPToolImportTaskRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPToolImportTaskResponse>(req, "DescribeCloudNativeAPIGatewayMCPToolImportTask");
        }

        /// <summary>
        /// This API is used to query the progress of a batch import task for MCP Tools.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPToolImportTaskRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPToolImportTaskResponse"/></returns>
        public DescribeCloudNativeAPIGatewayMCPToolImportTaskResponse DescribeCloudNativeAPIGatewayMCPToolImportTaskSync(DescribeCloudNativeAPIGatewayMCPToolImportTaskRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPToolImportTaskResponse>(req, "DescribeCloudNativeAPIGatewayMCPToolImportTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of AI Gateway MCP Tools.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPToolListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPToolListResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayMCPToolListResponse> DescribeCloudNativeAPIGatewayMCPToolList(DescribeCloudNativeAPIGatewayMCPToolListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPToolListResponse>(req, "DescribeCloudNativeAPIGatewayMCPToolList");
        }

        /// <summary>
        /// This API is used to query the list of AI Gateway MCP Tools.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPToolListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPToolListResponse"/></returns>
        public DescribeCloudNativeAPIGatewayMCPToolListResponse DescribeCloudNativeAPIGatewayMCPToolListSync(DescribeCloudNativeAPIGatewayMCPToolListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPToolListResponse>(req, "DescribeCloudNativeAPIGatewayMCPToolList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify a cloud-native intelligent gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPToolVersionRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPToolVersionResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayMCPToolVersionResponse> DescribeCloudNativeAPIGatewayMCPToolVersion(DescribeCloudNativeAPIGatewayMCPToolVersionRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPToolVersionResponse>(req, "DescribeCloudNativeAPIGatewayMCPToolVersion");
        }

        /// <summary>
        /// This API is used to modify a cloud-native intelligent gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPToolVersionRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPToolVersionResponse"/></returns>
        public DescribeCloudNativeAPIGatewayMCPToolVersionResponse DescribeCloudNativeAPIGatewayMCPToolVersionSync(DescribeCloudNativeAPIGatewayMCPToolVersionRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPToolVersionResponse>(req, "DescribeCloudNativeAPIGatewayMCPToolVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify a cloud-native intelligent gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPToolVersionListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPToolVersionListResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayMCPToolVersionListResponse> DescribeCloudNativeAPIGatewayMCPToolVersionList(DescribeCloudNativeAPIGatewayMCPToolVersionListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPToolVersionListResponse>(req, "DescribeCloudNativeAPIGatewayMCPToolVersionList");
        }

        /// <summary>
        /// This API is used to modify a cloud-native intelligent gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPToolVersionListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPToolVersionListResponse"/></returns>
        public DescribeCloudNativeAPIGatewayMCPToolVersionListResponse DescribeCloudNativeAPIGatewayMCPToolVersionListSync(DescribeCloudNativeAPIGatewayMCPToolVersionListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPToolVersionListResponse>(req, "DescribeCloudNativeAPIGatewayMCPToolVersionList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to parse importable MCP tools from an OpenAPI file.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPToolsFromFileRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPToolsFromFileResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayMCPToolsFromFileResponse> DescribeCloudNativeAPIGatewayMCPToolsFromFile(DescribeCloudNativeAPIGatewayMCPToolsFromFileRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPToolsFromFileResponse>(req, "DescribeCloudNativeAPIGatewayMCPToolsFromFile");
        }

        /// <summary>
        /// This API is used to parse importable MCP tools from an OpenAPI file.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayMCPToolsFromFileRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayMCPToolsFromFileResponse"/></returns>
        public DescribeCloudNativeAPIGatewayMCPToolsFromFileResponse DescribeCloudNativeAPIGatewayMCPToolsFromFileSync(DescribeCloudNativeAPIGatewayMCPToolsFromFileRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayMCPToolsFromFileResponse>(req, "DescribeCloudNativeAPIGatewayMCPToolsFromFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query key details. The SecretValue field is masked.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewaySecretKeyResponse> DescribeCloudNativeAPIGatewaySecretKey(DescribeCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewaySecretKeyResponse>(req, "DescribeCloudNativeAPIGatewaySecretKey");
        }

        /// <summary>
        /// This API is used to query key details. The SecretValue field is masked.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public DescribeCloudNativeAPIGatewaySecretKeyResponse DescribeCloudNativeAPIGatewaySecretKeySync(DescribeCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewaySecretKeyResponse>(req, "DescribeCloudNativeAPIGatewaySecretKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the key list.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewaySecretKeyListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewaySecretKeyListResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewaySecretKeyListResponse> DescribeCloudNativeAPIGatewaySecretKeyList(DescribeCloudNativeAPIGatewaySecretKeyListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewaySecretKeyListResponse>(req, "DescribeCloudNativeAPIGatewaySecretKeyList");
        }

        /// <summary>
        /// This API is used to query the key list.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewaySecretKeyListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewaySecretKeyListResponse"/></returns>
        public DescribeCloudNativeAPIGatewaySecretKeyListResponse DescribeCloudNativeAPIGatewaySecretKeyListSync(DescribeCloudNativeAPIGatewaySecretKeyListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewaySecretKeyListResponse>(req, "DescribeCloudNativeAPIGatewaySecretKeyList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the plaintext value of a key. The plaintext value of a KMS key cannot be obtained.
        /// [Consumer API Key Validity v1.0.7] The plaintext of a consumer ApiKey can be read only once: in this release, a newly created private System/AutoWithConsumer (including batch System) can be atomically consumed once by an authorized user. Custom, KMS, pre-upgrade existing keys, Public/SourceDeleted replicas, or keys that have already been displayed are rejected. If decryption fails, the Key is not consumed. If the response is lost, the opportunity is not restored. The response is still Result:string. Persistence, logging, and automatic retries are prohibited. Other types follow the original contract.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewaySecretKeyValueRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewaySecretKeyValueResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewaySecretKeyValueResponse> DescribeCloudNativeAPIGatewaySecretKeyValue(DescribeCloudNativeAPIGatewaySecretKeyValueRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewaySecretKeyValueResponse>(req, "DescribeCloudNativeAPIGatewaySecretKeyValue");
        }

        /// <summary>
        /// This API is used to query the plaintext value of a key. The plaintext value of a KMS key cannot be obtained.
        /// [Consumer API Key Validity v1.0.7] The plaintext of a consumer ApiKey can be read only once: in this release, a newly created private System/AutoWithConsumer (including batch System) can be atomically consumed once by an authorized user. Custom, KMS, pre-upgrade existing keys, Public/SourceDeleted replicas, or keys that have already been displayed are rejected. If decryption fails, the Key is not consumed. If the response is lost, the opportunity is not restored. The response is still Result:string. Persistence, logging, and automatic retries are prohibited. Other types follow the original contract.
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewaySecretKeyValueRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewaySecretKeyValueResponse"/></returns>
        public DescribeCloudNativeAPIGatewaySecretKeyValueResponse DescribeCloudNativeAPIGatewaySecretKeyValueSync(DescribeCloudNativeAPIGatewaySecretKeyValueRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewaySecretKeyValueResponse>(req, "DescribeCloudNativeAPIGatewaySecretKeyValue")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to synchronously export audit records from the CLS topic corresponding to RuntimeEventLog. Log delivery must be enabled first. A single export can return up to 1000 records. You can choose csv (default) or json. Result.Content is the Base64-encoded file content, not a download link. When Truncated=true, more records may exist. Narrow the time range and export them separately.
        /// 
        /// This product is cngw, and its version is 2023-04-18. Configure common parameters and signatures according to TencentCloud API specifications. In API Explorer, select the target environment. The sample request body contains only business parameters, and the Chinese diagnostic sample assumes the common parameter Language=zh-CN. All business fields in the response are located in Response.Result, and Response.RequestId is the TencentCloud API request ID. An HTTP success does not mean Result.Success=true. The sample IDs, domain names, and authentication values are placeholders and must be replaced with actual values.
        /// </summary>
        /// <param name="req"><see cref="ExportAIGWCustomGuardrailHitsRequest"/></param>
        /// <returns><see cref="ExportAIGWCustomGuardrailHitsResponse"/></returns>
        public Task<ExportAIGWCustomGuardrailHitsResponse> ExportAIGWCustomGuardrailHits(ExportAIGWCustomGuardrailHitsRequest req)
        {
            return InternalRequestAsync<ExportAIGWCustomGuardrailHitsResponse>(req, "ExportAIGWCustomGuardrailHits");
        }

        /// <summary>
        /// This API is used to synchronously export audit records from the CLS topic corresponding to RuntimeEventLog. Log delivery must be enabled first. A single export can return up to 1000 records. You can choose csv (default) or json. Result.Content is the Base64-encoded file content, not a download link. When Truncated=true, more records may exist. Narrow the time range and export them separately.
        /// 
        /// This product is cngw, and its version is 2023-04-18. Configure common parameters and signatures according to TencentCloud API specifications. In API Explorer, select the target environment. The sample request body contains only business parameters, and the Chinese diagnostic sample assumes the common parameter Language=zh-CN. All business fields in the response are located in Response.Result, and Response.RequestId is the TencentCloud API request ID. An HTTP success does not mean Result.Success=true. The sample IDs, domain names, and authentication values are placeholders and must be replaced with actual values.
        /// </summary>
        /// <param name="req"><see cref="ExportAIGWCustomGuardrailHitsRequest"/></param>
        /// <returns><see cref="ExportAIGWCustomGuardrailHitsResponse"/></returns>
        public ExportAIGWCustomGuardrailHitsResponse ExportAIGWCustomGuardrailHitsSync(ExportAIGWCustomGuardrailHitsRequest req)
        {
            return InternalRequestAsync<ExportAIGWCustomGuardrailHitsResponse>(req, "ExportAIGWCustomGuardrailHits")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify a custom security service policy. It supports direction-based review, external authentication, review windows, and priorities. Starting from version 3.9.9, a maximum of 50 policies can be bound to each capability of each resource in total. PII is counted separately for logs and forwarding. Repeated binding of the same resource and policy does not occupy additional quota. If the limit is exceeded, LimitExceeded.LimitExceeded is returned.
        /// </summary>
        /// <param name="req"><see cref="ModifyAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="ModifyAIGWCustomGuardrailPolicyResponse"/></returns>
        public Task<ModifyAIGWCustomGuardrailPolicyResponse> ModifyAIGWCustomGuardrailPolicy(ModifyAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<ModifyAIGWCustomGuardrailPolicyResponse>(req, "ModifyAIGWCustomGuardrailPolicy");
        }

        /// <summary>
        /// This API is used to modify a custom security service policy. It supports direction-based review, external authentication, review windows, and priorities. Starting from version 3.9.9, a maximum of 50 policies can be bound to each capability of each resource in total. PII is counted separately for logs and forwarding. Repeated binding of the same resource and policy does not occupy additional quota. If the limit is exceeded, LimitExceeded.LimitExceeded is returned.
        /// </summary>
        /// <param name="req"><see cref="ModifyAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="ModifyAIGWCustomGuardrailPolicyResponse"/></returns>
        public ModifyAIGWCustomGuardrailPolicyResponse ModifyAIGWCustomGuardrailPolicySync(ModifyAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<ModifyAIGWCustomGuardrailPolicyResponse>(req, "ModifyAIGWCustomGuardrailPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to enable, update, or disable an IP allowlist or blocklist for a specified model API. When enabling, you must provide the list type and IP address list. Each request overwrites the original configuration.
        /// </summary>
        /// <param name="req"><see cref="ModifyAIGWLLMModelAPIIPRestrictionRequest"/></param>
        /// <returns><see cref="ModifyAIGWLLMModelAPIIPRestrictionResponse"/></returns>
        public Task<ModifyAIGWLLMModelAPIIPRestrictionResponse> ModifyAIGWLLMModelAPIIPRestriction(ModifyAIGWLLMModelAPIIPRestrictionRequest req)
        {
            return InternalRequestAsync<ModifyAIGWLLMModelAPIIPRestrictionResponse>(req, "ModifyAIGWLLMModelAPIIPRestriction");
        }

        /// <summary>
        /// This API is used to enable, update, or disable an IP allowlist or blocklist for a specified model API. When enabling, you must provide the list type and IP address list. Each request overwrites the original configuration.
        /// </summary>
        /// <param name="req"><see cref="ModifyAIGWLLMModelAPIIPRestrictionRequest"/></param>
        /// <returns><see cref="ModifyAIGWLLMModelAPIIPRestrictionResponse"/></returns>
        public ModifyAIGWLLMModelAPIIPRestrictionResponse ModifyAIGWLLMModelAPIIPRestrictionSync(ModifyAIGWLLMModelAPIIPRestrictionRequest req)
        {
            return InternalRequestAsync<ModifyAIGWLLMModelAPIIPRestrictionResponse>(req, "ModifyAIGWLLMModelAPIIPRestriction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify an AI gateway model access group.
        /// </summary>
        /// <param name="req"><see cref="ModifyAIGWMAGRequest"/></param>
        /// <returns><see cref="ModifyAIGWMAGResponse"/></returns>
        public Task<ModifyAIGWMAGResponse> ModifyAIGWMAG(ModifyAIGWMAGRequest req)
        {
            return InternalRequestAsync<ModifyAIGWMAGResponse>(req, "ModifyAIGWMAG");
        }

        /// <summary>
        /// This API is used to modify an AI gateway model access group.
        /// </summary>
        /// <param name="req"><see cref="ModifyAIGWMAGRequest"/></param>
        /// <returns><see cref="ModifyAIGWMAGResponse"/></returns>
        public ModifyAIGWMAGResponse ModifyAIGWMAGSync(ModifyAIGWMAGRequest req)
        {
            return InternalRequestAsync<ModifyAIGWMAGResponse>(req, "ModifyAIGWMAG")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify AI gateway quotas.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayAIQuotaRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayAIQuotaResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayAIQuotaResponse> ModifyCloudNativeAPIGatewayAIQuota(ModifyCloudNativeAPIGatewayAIQuotaRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayAIQuotaResponse>(req, "ModifyCloudNativeAPIGatewayAIQuota");
        }

        /// <summary>
        /// This API is used to modify AI gateway quotas.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayAIQuotaRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayAIQuotaResponse"/></returns>
        public ModifyCloudNativeAPIGatewayAIQuotaResponse ModifyCloudNativeAPIGatewayAIQuotaSync(ModifyCloudNativeAPIGatewayAIQuotaRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayAIQuotaResponse>(req, "ModifyCloudNativeAPIGatewayAIQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the AI service source of a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayAIServiceSourceRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayAIServiceSourceResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayAIServiceSourceResponse> ModifyCloudNativeAPIGatewayAIServiceSource(ModifyCloudNativeAPIGatewayAIServiceSourceRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayAIServiceSourceResponse>(req, "ModifyCloudNativeAPIGatewayAIServiceSource");
        }

        /// <summary>
        /// This API is used to modify the AI service source of a cloud-native gateway.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayAIServiceSourceRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayAIServiceSourceResponse"/></returns>
        public ModifyCloudNativeAPIGatewayAIServiceSourceResponse ModifyCloudNativeAPIGatewayAIServiceSourceSync(ModifyCloudNativeAPIGatewayAIServiceSourceRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayAIServiceSourceResponse>(req, "ModifyCloudNativeAPIGatewayAIServiceSource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify an AI gateway consumer.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayConsumerResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayConsumerResponse> ModifyCloudNativeAPIGatewayConsumer(ModifyCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayConsumerResponse>(req, "ModifyCloudNativeAPIGatewayConsumer");
        }

        /// <summary>
        /// This API is used to modify an AI gateway consumer.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayConsumerResponse"/></returns>
        public ModifyCloudNativeAPIGatewayConsumerResponse ModifyCloudNativeAPIGatewayConsumerSync(ModifyCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayConsumerResponse>(req, "ModifyCloudNativeAPIGatewayConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify a consumer group.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayConsumerGroupResponse> ModifyCloudNativeAPIGatewayConsumerGroup(ModifyCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayConsumerGroupResponse>(req, "ModifyCloudNativeAPIGatewayConsumerGroup");
        }

        /// <summary>
        /// This API is used to modify a consumer group.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public ModifyCloudNativeAPIGatewayConsumerGroupResponse ModifyCloudNativeAPIGatewayConsumerGroupSync(ModifyCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayConsumerGroupResponse>(req, "ModifyCloudNativeAPIGatewayConsumerGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify an LLM model API. AUTO intelligent routing can enable intelligent compression through ModelServiceRoute.AutoRouteConfig.CompressionEnabled, which requires the Chat scenario, gateway version 3.9.9 or later, and context compression capability. CompressionStatus and CompressionError are read-only query fields and are ignored when submitted. Sensitive information routing can reference enabled content security policies that cover this model API through SensitiveWordRoute.PolicyIds.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayLLMModelAPIResponse> ModifyCloudNativeAPIGatewayLLMModelAPI(ModifyCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayLLMModelAPIResponse>(req, "ModifyCloudNativeAPIGatewayLLMModelAPI");
        }

        /// <summary>
        /// This API is used to modify an LLM model API. AUTO intelligent routing can enable intelligent compression through ModelServiceRoute.AutoRouteConfig.CompressionEnabled, which requires the Chat scenario, gateway version 3.9.9 or later, and context compression capability. CompressionStatus and CompressionError are read-only query fields and are ignored when submitted. Sensitive information routing can reference enabled content security policies that cover this model API through SensitiveWordRoute.PolicyIds.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public ModifyCloudNativeAPIGatewayLLMModelAPIResponse ModifyCloudNativeAPIGatewayLLMModelAPISync(ModifyCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayLLMModelAPIResponse>(req, "ModifyCloudNativeAPIGatewayLLMModelAPI")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the unit price configuration of an LLM model.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayLLMModelPriceRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayLLMModelPriceResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayLLMModelPriceResponse> ModifyCloudNativeAPIGatewayLLMModelPrice(ModifyCloudNativeAPIGatewayLLMModelPriceRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayLLMModelPriceResponse>(req, "ModifyCloudNativeAPIGatewayLLMModelPrice");
        }

        /// <summary>
        /// This API is used to modify the unit price configuration of an LLM model.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayLLMModelPriceRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayLLMModelPriceResponse"/></returns>
        public ModifyCloudNativeAPIGatewayLLMModelPriceResponse ModifyCloudNativeAPIGatewayLLMModelPriceSync(ModifyCloudNativeAPIGatewayLLMModelPriceRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayLLMModelPriceResponse>(req, "ModifyCloudNativeAPIGatewayLLMModelPrice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify an LLM ModelService.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayLLMModelServiceResponse> ModifyCloudNativeAPIGatewayLLMModelService(ModifyCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayLLMModelServiceResponse>(req, "ModifyCloudNativeAPIGatewayLLMModelService");
        }

        /// <summary>
        /// This API is used to modify an LLM ModelService.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public ModifyCloudNativeAPIGatewayLLMModelServiceResponse ModifyCloudNativeAPIGatewayLLMModelServiceSync(ModifyCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayLLMModelServiceResponse>(req, "ModifyCloudNativeAPIGatewayLLMModelService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain COS-related information before uploading a plugin.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPRouteRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPRouteResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayMCPRouteResponse> ModifyCloudNativeAPIGatewayMCPRoute(ModifyCloudNativeAPIGatewayMCPRouteRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPRouteResponse>(req, "ModifyCloudNativeAPIGatewayMCPRoute");
        }

        /// <summary>
        /// This API is used to obtain COS-related information before uploading a plugin.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPRouteRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPRouteResponse"/></returns>
        public ModifyCloudNativeAPIGatewayMCPRouteResponse ModifyCloudNativeAPIGatewayMCPRouteSync(ModifyCloudNativeAPIGatewayMCPRouteRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPRouteResponse>(req, "ModifyCloudNativeAPIGatewayMCPRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain COS-related information before uploading a plugin.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPRouteStatusRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPRouteStatusResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayMCPRouteStatusResponse> ModifyCloudNativeAPIGatewayMCPRouteStatus(ModifyCloudNativeAPIGatewayMCPRouteStatusRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPRouteStatusResponse>(req, "ModifyCloudNativeAPIGatewayMCPRouteStatus");
        }

        /// <summary>
        /// This API is used to obtain COS-related information before uploading a plugin.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPRouteStatusRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPRouteStatusResponse"/></returns>
        public ModifyCloudNativeAPIGatewayMCPRouteStatusResponse ModifyCloudNativeAPIGatewayMCPRouteStatusSync(ModifyCloudNativeAPIGatewayMCPRouteStatusRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPRouteStatusResponse>(req, "ModifyCloudNativeAPIGatewayMCPRouteStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the MCP service configuration.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPServerRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPServerResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayMCPServerResponse> ModifyCloudNativeAPIGatewayMCPServer(ModifyCloudNativeAPIGatewayMCPServerRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPServerResponse>(req, "ModifyCloudNativeAPIGatewayMCPServer");
        }

        /// <summary>
        /// This API is used to modify the MCP service configuration.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPServerRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPServerResponse"/></returns>
        public ModifyCloudNativeAPIGatewayMCPServerResponse ModifyCloudNativeAPIGatewayMCPServerSync(ModifyCloudNativeAPIGatewayMCPServerRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPServerResponse>(req, "ModifyCloudNativeAPIGatewayMCPServer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the MCP Server ACL.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPServerACLRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPServerACLResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayMCPServerACLResponse> ModifyCloudNativeAPIGatewayMCPServerACL(ModifyCloudNativeAPIGatewayMCPServerACLRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPServerACLResponse>(req, "ModifyCloudNativeAPIGatewayMCPServerACL");
        }

        /// <summary>
        /// This API is used to modify the MCP Server ACL.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPServerACLRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPServerACLResponse"/></returns>
        public ModifyCloudNativeAPIGatewayMCPServerACLResponse ModifyCloudNativeAPIGatewayMCPServerACLSync(ModifyCloudNativeAPIGatewayMCPServerACLRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPServerACLResponse>(req, "ModifyCloudNativeAPIGatewayMCPServerACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the authentication configuration of an MCP Server.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPServerAuthRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPServerAuthResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayMCPServerAuthResponse> ModifyCloudNativeAPIGatewayMCPServerAuth(ModifyCloudNativeAPIGatewayMCPServerAuthRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPServerAuthResponse>(req, "ModifyCloudNativeAPIGatewayMCPServerAuth");
        }

        /// <summary>
        /// This API is used to modify the authentication configuration of an MCP Server.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPServerAuthRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPServerAuthResponse"/></returns>
        public ModifyCloudNativeAPIGatewayMCPServerAuthResponse ModifyCloudNativeAPIGatewayMCPServerAuthSync(ModifyCloudNativeAPIGatewayMCPServerAuthRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPServerAuthResponse>(req, "ModifyCloudNativeAPIGatewayMCPServerAuth")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create an AI Gateway MCP Server.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPServerStatusRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPServerStatusResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayMCPServerStatusResponse> ModifyCloudNativeAPIGatewayMCPServerStatus(ModifyCloudNativeAPIGatewayMCPServerStatusRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPServerStatusResponse>(req, "ModifyCloudNativeAPIGatewayMCPServerStatus");
        }

        /// <summary>
        /// This API is used to create an AI Gateway MCP Server.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPServerStatusRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPServerStatusResponse"/></returns>
        public ModifyCloudNativeAPIGatewayMCPServerStatusResponse ModifyCloudNativeAPIGatewayMCPServerStatusSync(ModifyCloudNativeAPIGatewayMCPServerStatusRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPServerStatusResponse>(req, "ModifyCloudNativeAPIGatewayMCPServerStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify an AI Gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPToolRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPToolResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayMCPToolResponse> ModifyCloudNativeAPIGatewayMCPTool(ModifyCloudNativeAPIGatewayMCPToolRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPToolResponse>(req, "ModifyCloudNativeAPIGatewayMCPTool");
        }

        /// <summary>
        /// This API is used to modify an AI Gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPToolRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPToolResponse"/></returns>
        public ModifyCloudNativeAPIGatewayMCPToolResponse ModifyCloudNativeAPIGatewayMCPToolSync(ModifyCloudNativeAPIGatewayMCPToolRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPToolResponse>(req, "ModifyCloudNativeAPIGatewayMCPTool")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the MCP Server Tool ACL.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPToolACLRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPToolACLResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayMCPToolACLResponse> ModifyCloudNativeAPIGatewayMCPToolACL(ModifyCloudNativeAPIGatewayMCPToolACLRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPToolACLResponse>(req, "ModifyCloudNativeAPIGatewayMCPToolACL");
        }

        /// <summary>
        /// This API is used to modify the MCP Server Tool ACL.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPToolACLRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPToolACLResponse"/></returns>
        public ModifyCloudNativeAPIGatewayMCPToolACLResponse ModifyCloudNativeAPIGatewayMCPToolACLSync(ModifyCloudNativeAPIGatewayMCPToolACLRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPToolACLResponse>(req, "ModifyCloudNativeAPIGatewayMCPToolACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the online/offline status of an AI Gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPToolStatusRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPToolStatusResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayMCPToolStatusResponse> ModifyCloudNativeAPIGatewayMCPToolStatus(ModifyCloudNativeAPIGatewayMCPToolStatusRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPToolStatusResponse>(req, "ModifyCloudNativeAPIGatewayMCPToolStatus");
        }

        /// <summary>
        /// This API is used to modify the online/offline status of an AI Gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayMCPToolStatusRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayMCPToolStatusResponse"/></returns>
        public ModifyCloudNativeAPIGatewayMCPToolStatusResponse ModifyCloudNativeAPIGatewayMCPToolStatusSync(ModifyCloudNativeAPIGatewayMCPToolStatusRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayMCPToolStatusResponse>(req, "ModifyCloudNativeAPIGatewayMCPToolStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify an AI gateway key.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewaySecretKeyResponse> ModifyCloudNativeAPIGatewaySecretKey(ModifyCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewaySecretKeyResponse>(req, "ModifyCloudNativeAPIGatewaySecretKey");
        }

        /// <summary>
        /// This API is used to modify an AI gateway key.
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public ModifyCloudNativeAPIGatewaySecretKeyResponse ModifyCloudNativeAPIGatewaySecretKeySync(ModifyCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewaySecretKeyResponse>(req, "ModifyCloudNativeAPIGatewaySecretKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to remove a consumer group authorization from a resource (model API / MCP Server).
        /// </summary>
        /// <param name="req"><see cref="RemoveCloudNativeAPIGatewayConsumerGroupAuthRequest"/></param>
        /// <returns><see cref="RemoveCloudNativeAPIGatewayConsumerGroupAuthResponse"/></returns>
        public Task<RemoveCloudNativeAPIGatewayConsumerGroupAuthResponse> RemoveCloudNativeAPIGatewayConsumerGroupAuth(RemoveCloudNativeAPIGatewayConsumerGroupAuthRequest req)
        {
            return InternalRequestAsync<RemoveCloudNativeAPIGatewayConsumerGroupAuthResponse>(req, "RemoveCloudNativeAPIGatewayConsumerGroupAuth");
        }

        /// <summary>
        /// This API is used to remove a consumer group authorization from a resource (model API / MCP Server).
        /// </summary>
        /// <param name="req"><see cref="RemoveCloudNativeAPIGatewayConsumerGroupAuthRequest"/></param>
        /// <returns><see cref="RemoveCloudNativeAPIGatewayConsumerGroupAuthResponse"/></returns>
        public RemoveCloudNativeAPIGatewayConsumerGroupAuthResponse RemoveCloudNativeAPIGatewayConsumerGroupAuthSync(RemoveCloudNativeAPIGatewayConsumerGroupAuthRequest req)
        {
            return InternalRequestAsync<RemoveCloudNativeAPIGatewayConsumerGroupAuthResponse>(req, "RemoveCloudNativeAPIGatewayConsumerGroupAuth")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to remove a consumer from a consumer group.
        /// </summary>
        /// <param name="req"><see cref="RemoveCloudNativeAPIGatewayConsumerInGroupRequest"/></param>
        /// <returns><see cref="RemoveCloudNativeAPIGatewayConsumerInGroupResponse"/></returns>
        public Task<RemoveCloudNativeAPIGatewayConsumerInGroupResponse> RemoveCloudNativeAPIGatewayConsumerInGroup(RemoveCloudNativeAPIGatewayConsumerInGroupRequest req)
        {
            return InternalRequestAsync<RemoveCloudNativeAPIGatewayConsumerInGroupResponse>(req, "RemoveCloudNativeAPIGatewayConsumerInGroup");
        }

        /// <summary>
        /// This API is used to remove a consumer from a consumer group.
        /// </summary>
        /// <param name="req"><see cref="RemoveCloudNativeAPIGatewayConsumerInGroupRequest"/></param>
        /// <returns><see cref="RemoveCloudNativeAPIGatewayConsumerInGroupResponse"/></returns>
        public RemoveCloudNativeAPIGatewayConsumerInGroupResponse RemoveCloudNativeAPIGatewayConsumerInGroupSync(RemoveCloudNativeAPIGatewayConsumerInGroupRequest req)
        {
            return InternalRequestAsync<RemoveCloudNativeAPIGatewayConsumerInGroupResponse>(req, "RemoveCloudNativeAPIGatewayConsumerInGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify a cloud-native intelligent gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="RollbackCloudNativeAPIGatewayMCPToolVersionRequest"/></param>
        /// <returns><see cref="RollbackCloudNativeAPIGatewayMCPToolVersionResponse"/></returns>
        public Task<RollbackCloudNativeAPIGatewayMCPToolVersionResponse> RollbackCloudNativeAPIGatewayMCPToolVersion(RollbackCloudNativeAPIGatewayMCPToolVersionRequest req)
        {
            return InternalRequestAsync<RollbackCloudNativeAPIGatewayMCPToolVersionResponse>(req, "RollbackCloudNativeAPIGatewayMCPToolVersion");
        }

        /// <summary>
        /// This API is used to modify a cloud-native intelligent gateway MCP Tool.
        /// </summary>
        /// <param name="req"><see cref="RollbackCloudNativeAPIGatewayMCPToolVersionRequest"/></param>
        /// <returns><see cref="RollbackCloudNativeAPIGatewayMCPToolVersionResponse"/></returns>
        public RollbackCloudNativeAPIGatewayMCPToolVersionResponse RollbackCloudNativeAPIGatewayMCPToolVersionSync(RollbackCloudNativeAPIGatewayMCPToolVersionRequest req)
        {
            return InternalRequestAsync<RollbackCloudNativeAPIGatewayMCPToolVersionResponse>(req, "RollbackCloudNativeAPIGatewayMCPToolVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to unbind a key.
        /// </summary>
        /// <param name="req"><see cref="UnbindCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="UnbindCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public Task<UnbindCloudNativeAPIGatewaySecretKeyResponse> UnbindCloudNativeAPIGatewaySecretKey(UnbindCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<UnbindCloudNativeAPIGatewaySecretKeyResponse>(req, "UnbindCloudNativeAPIGatewaySecretKey");
        }

        /// <summary>
        /// This API is used to unbind a key.
        /// </summary>
        /// <param name="req"><see cref="UnbindCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="UnbindCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public UnbindCloudNativeAPIGatewaySecretKeyResponse UnbindCloudNativeAPIGatewaySecretKeySync(UnbindCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<UnbindCloudNativeAPIGatewaySecretKeyResponse>(req, "UnbindCloudNativeAPIGatewaySecretKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to import MCP Tools parsed from OpenAPI files in batches.
        /// </summary>
        /// <param name="req"><see cref="UpdateCloudNativeAPIGatewayMCPToolsRequest"/></param>
        /// <returns><see cref="UpdateCloudNativeAPIGatewayMCPToolsResponse"/></returns>
        public Task<UpdateCloudNativeAPIGatewayMCPToolsResponse> UpdateCloudNativeAPIGatewayMCPTools(UpdateCloudNativeAPIGatewayMCPToolsRequest req)
        {
            return InternalRequestAsync<UpdateCloudNativeAPIGatewayMCPToolsResponse>(req, "UpdateCloudNativeAPIGatewayMCPTools");
        }

        /// <summary>
        /// This API is used to import MCP Tools parsed from OpenAPI files in batches.
        /// </summary>
        /// <param name="req"><see cref="UpdateCloudNativeAPIGatewayMCPToolsRequest"/></param>
        /// <returns><see cref="UpdateCloudNativeAPIGatewayMCPToolsResponse"/></returns>
        public UpdateCloudNativeAPIGatewayMCPToolsResponse UpdateCloudNativeAPIGatewayMCPToolsSync(UpdateCloudNativeAPIGatewayMCPToolsRequest req)
        {
            return InternalRequestAsync<UpdateCloudNativeAPIGatewayMCPToolsResponse>(req, "UpdateCloudNativeAPIGatewayMCPTools")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
