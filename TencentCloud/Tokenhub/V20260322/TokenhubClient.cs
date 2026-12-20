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

namespace TencentCloud.Tokenhub.V20260322
{

   using System.Threading.Tasks;
   using TencentCloud.Tokenhub.V20260322.Models;

   public class TokenhubClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "tokenhub.intl.tencentcloudapi.com";
       private const string version = "2026-03-22";
       private const string sdkVersion = "SDK_NET_3.0.1449";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public TokenhubClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.EN_US })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public TokenhubClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// Create an API key.
        /// 
        /// Create an API key. The API Key ID will be returned upon success. Specify the platform type, binding method, and initial status.
        /// </summary>
        /// <param name="req"><see cref="CreateApiKeyRequest"/></param>
        /// <returns><see cref="CreateApiKeyResponse"/></returns>
        public Task<CreateApiKeyResponse> CreateApiKey(CreateApiKeyRequest req)
        {
            return InternalRequestAsync<CreateApiKeyResponse>(req, "CreateApiKey");
        }

        /// <summary>
        /// Create an API key.
        /// 
        /// Create an API key. The API Key ID will be returned upon success. Specify the platform type, binding method, and initial status.
        /// </summary>
        /// <param name="req"><see cref="CreateApiKeyRequest"/></param>
        /// <returns><see cref="CreateApiKeyResponse"/></returns>
        public CreateApiKeyResponse CreateApiKeySync(CreateApiKeyRequest req)
        {
            return InternalRequestAsync<CreateApiKeyResponse>(req, "CreateApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a termbase. A single user can create up to 50 termbases by default.
        /// 
        /// Create a new translation termbase in this application to map terms from a custom source language to a target language. Return the termbase ID upon success. You can use this ID to carry out other management operations on terminology entries.
        /// </summary>
        /// <param name="req"><see cref="CreateGlossaryRequest"/></param>
        /// <returns><see cref="CreateGlossaryResponse"/></returns>
        public Task<CreateGlossaryResponse> CreateGlossary(CreateGlossaryRequest req)
        {
            return InternalRequestAsync<CreateGlossaryResponse>(req, "CreateGlossary");
        }

        /// <summary>
        /// This API is used to create a termbase. A single user can create up to 50 termbases by default.
        /// 
        /// Create a new translation termbase in this application to map terms from a custom source language to a target language. Return the termbase ID upon success. You can use this ID to carry out other management operations on terminology entries.
        /// </summary>
        /// <param name="req"><see cref="CreateGlossaryRequest"/></param>
        /// <returns><see cref="CreateGlossaryResponse"/></returns>
        public CreateGlossaryResponse CreateGlossarySync(CreateGlossaryRequest req)
        {
            return InternalRequestAsync<CreateGlossaryResponse>(req, "CreateGlossary")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Batch create terminology entries.
        /// 
        /// Batch create terminology entries in a specified termbase. Up to 100 entries can be created at a time.
        /// A termbase can contain up to 10,000 term pairs by default.
        /// </summary>
        /// <param name="req"><see cref="CreateGlossaryEntriesRequest"/></param>
        /// <returns><see cref="CreateGlossaryEntriesResponse"/></returns>
        public Task<CreateGlossaryEntriesResponse> CreateGlossaryEntries(CreateGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<CreateGlossaryEntriesResponse>(req, "CreateGlossaryEntries");
        }

        /// <summary>
        /// Batch create terminology entries.
        /// 
        /// Batch create terminology entries in a specified termbase. Up to 100 entries can be created at a time.
        /// A termbase can contain up to 10,000 term pairs by default.
        /// </summary>
        /// <param name="req"><see cref="CreateGlossaryEntriesRequest"/></param>
        /// <returns><see cref="CreateGlossaryEntriesResponse"/></returns>
        public CreateGlossaryEntriesResponse CreateGlossaryEntriesSync(CreateGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<CreateGlossaryEntriesResponse>(req, "CreateGlossaryEntries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create TokenPlan API keys in batches.
        /// 
        /// Import a name prefix and quantity to automatically generate names in the `{Api Key Name}-{serial number}` format (for example, aaa-1, aaa-2). Duplicate names are allowed. Partial success is supported for up to 100 entries.
        /// </summary>
        /// <param name="req"><see cref="CreateTokenPlanApiKeysRequest"/></param>
        /// <returns><see cref="CreateTokenPlanApiKeysResponse"/></returns>
        public Task<CreateTokenPlanApiKeysResponse> CreateTokenPlanApiKeys(CreateTokenPlanApiKeysRequest req)
        {
            return InternalRequestAsync<CreateTokenPlanApiKeysResponse>(req, "CreateTokenPlanApiKeys");
        }

        /// <summary>
        /// This API is used to create TokenPlan API keys in batches.
        /// 
        /// Import a name prefix and quantity to automatically generate names in the `{Api Key Name}-{serial number}` format (for example, aaa-1, aaa-2). Duplicate names are allowed. Partial success is supported for up to 100 entries.
        /// </summary>
        /// <param name="req"><see cref="CreateTokenPlanApiKeysRequest"/></param>
        /// <returns><see cref="CreateTokenPlanApiKeysResponse"/></returns>
        public CreateTokenPlanApiKeysResponse CreateTokenPlanApiKeysSync(CreateTokenPlanApiKeysRequest req)
        {
            return InternalRequestAsync<CreateTokenPlanApiKeysResponse>(req, "CreateTokenPlanApiKeys")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Purchase a package (reactivating an expired package renewal is also implemented through this API, and the expired package teamId is required. Note: after the renewal is successful, the total cycle count (TotalCycles) of the package will include historical cycles. The actual effective cycle of the package is based on the effective time (StartTime) and expiration time (ExpireTime)).
        /// 
        /// Initiate an order for a TokenPlan package and complete payment. Return the order ID and associated sub-orders and resource information upon success.
        /// </summary>
        /// <param name="req"><see cref="CreateTokenPlanTeamOrderAndBuyRequest"/></param>
        /// <returns><see cref="CreateTokenPlanTeamOrderAndBuyResponse"/></returns>
        public Task<CreateTokenPlanTeamOrderAndBuyResponse> CreateTokenPlanTeamOrderAndBuy(CreateTokenPlanTeamOrderAndBuyRequest req)
        {
            return InternalRequestAsync<CreateTokenPlanTeamOrderAndBuyResponse>(req, "CreateTokenPlanTeamOrderAndBuy");
        }

        /// <summary>
        /// Purchase a package (reactivating an expired package renewal is also implemented through this API, and the expired package teamId is required. Note: after the renewal is successful, the total cycle count (TotalCycles) of the package will include historical cycles. The actual effective cycle of the package is based on the effective time (StartTime) and expiration time (ExpireTime)).
        /// 
        /// Initiate an order for a TokenPlan package and complete payment. Return the order ID and associated sub-orders and resource information upon success.
        /// </summary>
        /// <param name="req"><see cref="CreateTokenPlanTeamOrderAndBuyRequest"/></param>
        /// <returns><see cref="CreateTokenPlanTeamOrderAndBuyResponse"/></returns>
        public CreateTokenPlanTeamOrderAndBuyResponse CreateTokenPlanTeamOrderAndBuySync(CreateTokenPlanTeamOrderAndBuyRequest req)
        {
            return InternalRequestAsync<CreateTokenPlanTeamOrderAndBuyResponse>(req, "CreateTokenPlanTeamOrderAndBuy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Delete the specified API key and clean up associated model binding relationships.
        /// </summary>
        /// <param name="req"><see cref="DeleteApiKeyRequest"/></param>
        /// <returns><see cref="DeleteApiKeyResponse"/></returns>
        public Task<DeleteApiKeyResponse> DeleteApiKey(DeleteApiKeyRequest req)
        {
            return InternalRequestAsync<DeleteApiKeyResponse>(req, "DeleteApiKey");
        }

        /// <summary>
        /// Delete the specified API key and clean up associated model binding relationships.
        /// </summary>
        /// <param name="req"><see cref="DeleteApiKeyRequest"/></param>
        /// <returns><see cref="DeleteApiKeyResponse"/></returns>
        public DeleteApiKeyResponse DeleteApiKeySync(DeleteApiKeyRequest req)
        {
            return InternalRequestAsync<DeleteApiKeyResponse>(req, "DeleteApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete an inference service.
        /// 
        /// This API is used to delete a specified reasoning server endpoint. This operation is irreversible. After calling the API, if the corresponding endpoint cannot be queried through the DescribeEndpoint API, it indicates successful deletion.
        /// </summary>
        /// <param name="req"><see cref="DeleteEndpointRequest"/></param>
        /// <returns><see cref="DeleteEndpointResponse"/></returns>
        public Task<DeleteEndpointResponse> DeleteEndpoint(DeleteEndpointRequest req)
        {
            return InternalRequestAsync<DeleteEndpointResponse>(req, "DeleteEndpoint");
        }

        /// <summary>
        /// This API is used to delete an inference service.
        /// 
        /// This API is used to delete a specified reasoning server endpoint. This operation is irreversible. After calling the API, if the corresponding endpoint cannot be queried through the DescribeEndpoint API, it indicates successful deletion.
        /// </summary>
        /// <param name="req"><see cref="DeleteEndpointRequest"/></param>
        /// <returns><see cref="DeleteEndpointResponse"/></returns>
        public DeleteEndpointResponse DeleteEndpointSync(DeleteEndpointRequest req)
        {
            return InternalRequestAsync<DeleteEndpointResponse>(req, "DeleteEndpoint")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Delete a termbase.
        /// 
        /// Deletes a specified Termbase and all its terminology entries. The deletion is idempotent and returns success for a non-existing Termbase. After calling the API, if the corresponding Termbase cannot be queried through the DescribeGlossaries API, it indicates successful deletion.
        /// </summary>
        /// <param name="req"><see cref="DeleteGlossaryRequest"/></param>
        /// <returns><see cref="DeleteGlossaryResponse"/></returns>
        public Task<DeleteGlossaryResponse> DeleteGlossary(DeleteGlossaryRequest req)
        {
            return InternalRequestAsync<DeleteGlossaryResponse>(req, "DeleteGlossary");
        }

        /// <summary>
        /// Delete a termbase.
        /// 
        /// Deletes a specified Termbase and all its terminology entries. The deletion is idempotent and returns success for a non-existing Termbase. After calling the API, if the corresponding Termbase cannot be queried through the DescribeGlossaries API, it indicates successful deletion.
        /// </summary>
        /// <param name="req"><see cref="DeleteGlossaryRequest"/></param>
        /// <returns><see cref="DeleteGlossaryResponse"/></returns>
        public DeleteGlossaryResponse DeleteGlossarySync(DeleteGlossaryRequest req)
        {
            return InternalRequestAsync<DeleteGlossaryResponse>(req, "DeleteGlossary")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Delete terminology entries in batches.
        /// 
        /// Delete terminology entries in batches under a specified termbase. Delete up to 200 entries at a time. If the termbase does not exist or is not within this application, a ResourceNotFound error is returned.
        /// </summary>
        /// <param name="req"><see cref="DeleteGlossaryEntriesRequest"/></param>
        /// <returns><see cref="DeleteGlossaryEntriesResponse"/></returns>
        public Task<DeleteGlossaryEntriesResponse> DeleteGlossaryEntries(DeleteGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<DeleteGlossaryEntriesResponse>(req, "DeleteGlossaryEntries");
        }

        /// <summary>
        /// Delete terminology entries in batches.
        /// 
        /// Delete terminology entries in batches under a specified termbase. Delete up to 200 entries at a time. If the termbase does not exist or is not within this application, a ResourceNotFound error is returned.
        /// </summary>
        /// <param name="req"><see cref="DeleteGlossaryEntriesRequest"/></param>
        /// <returns><see cref="DeleteGlossaryEntriesResponse"/></returns>
        public DeleteGlossaryEntriesResponse DeleteGlossaryEntriesSync(DeleteGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<DeleteGlossaryEntriesResponse>(req, "DeleteGlossaryEntries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Delete the TokenPlan API key.
        /// 
        /// Simultaneously delete the limit center sub-limit package and notify the Notification Gateway to purge cache.
        /// </summary>
        /// <param name="req"><see cref="DeleteTokenPlanApiKeyRequest"/></param>
        /// <returns><see cref="DeleteTokenPlanApiKeyResponse"/></returns>
        public Task<DeleteTokenPlanApiKeyResponse> DeleteTokenPlanApiKey(DeleteTokenPlanApiKeyRequest req)
        {
            return InternalRequestAsync<DeleteTokenPlanApiKeyResponse>(req, "DeleteTokenPlanApiKey");
        }

        /// <summary>
        /// Delete the TokenPlan API key.
        /// 
        /// Simultaneously delete the limit center sub-limit package and notify the Notification Gateway to purge cache.
        /// </summary>
        /// <param name="req"><see cref="DeleteTokenPlanApiKeyRequest"/></param>
        /// <returns><see cref="DeleteTokenPlanApiKeyResponse"/></returns>
        public DeleteTokenPlanApiKeyResponse DeleteTokenPlanApiKeySync(DeleteTokenPlanApiKeyRequest req)
        {
            return InternalRequestAsync<DeleteTokenPlanApiKeyResponse>(req, "DeleteTokenPlanApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the details of an API key by API Key ID or key value and return the plaintext key. You need to import at least one of ApiKeyId and ApiKey, preferentially use ApiKeyId.
        /// </summary>
        /// <param name="req"><see cref="DescribeApiKeyRequest"/></param>
        /// <returns><see cref="DescribeApiKeyResponse"/></returns>
        public Task<DescribeApiKeyResponse> DescribeApiKey(DescribeApiKeyRequest req)
        {
            return InternalRequestAsync<DescribeApiKeyResponse>(req, "DescribeApiKey");
        }

        /// <summary>
        /// This API is used to query the details of an API key by API Key ID or key value and return the plaintext key. You need to import at least one of ApiKeyId and ApiKey, preferentially use ApiKeyId.
        /// </summary>
        /// <param name="req"><see cref="DescribeApiKeyRequest"/></param>
        /// <returns><see cref="DescribeApiKeyResponse"/></returns>
        public DescribeApiKeyResponse DescribeApiKeySync(DescribeApiKeyRequest req)
        {
            return InternalRequestAsync<DescribeApiKeyResponse>(req, "DescribeApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the API key list.
        /// 
        /// This API is used to check the current user's API key list with masking display of key values. Pagination, filtering, and sorting are supported.
        /// </summary>
        /// <param name="req"><see cref="DescribeApiKeyListRequest"/></param>
        /// <returns><see cref="DescribeApiKeyListResponse"/></returns>
        public Task<DescribeApiKeyListResponse> DescribeApiKeyList(DescribeApiKeyListRequest req)
        {
            return InternalRequestAsync<DescribeApiKeyListResponse>(req, "DescribeApiKeyList");
        }

        /// <summary>
        /// Query the API key list.
        /// 
        /// This API is used to check the current user's API key list with masking display of key values. Pagination, filtering, and sorting are supported.
        /// </summary>
        /// <param name="req"><see cref="DescribeApiKeyListRequest"/></param>
        /// <returns><see cref="DescribeApiKeyListResponse"/></returns>
        public DescribeApiKeyListResponse DescribeApiKeyListSync(DescribeApiKeyListRequest req)
        {
            return InternalRequestAsync<DescribeApiKeyListResponse>(req, "DescribeApiKeyList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query inference service details.
        /// 
        /// This API is used to query detailed information of an inference service by its ID, including billing information, free quota, and API call address.
        /// </summary>
        /// <param name="req"><see cref="DescribeEndpointRequest"/></param>
        /// <returns><see cref="DescribeEndpointResponse"/></returns>
        public Task<DescribeEndpointResponse> DescribeEndpoint(DescribeEndpointRequest req)
        {
            return InternalRequestAsync<DescribeEndpointResponse>(req, "DescribeEndpoint");
        }

        /// <summary>
        /// Query inference service details.
        /// 
        /// This API is used to query detailed information of an inference service by its ID, including billing information, free quota, and API call address.
        /// </summary>
        /// <param name="req"><see cref="DescribeEndpointRequest"/></param>
        /// <returns><see cref="DescribeEndpointResponse"/></returns>
        public DescribeEndpointResponse DescribeEndpointSync(DescribeEndpointRequest req)
        {
            return InternalRequestAsync<DescribeEndpointResponse>(req, "DescribeEndpoint")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the terminology repository list.
        /// 
        /// Query the termbase list under this application. Pagination, filtering, and sorting are supported.
        /// </summary>
        /// <param name="req"><see cref="DescribeGlossariesRequest"/></param>
        /// <returns><see cref="DescribeGlossariesResponse"/></returns>
        public Task<DescribeGlossariesResponse> DescribeGlossaries(DescribeGlossariesRequest req)
        {
            return InternalRequestAsync<DescribeGlossariesResponse>(req, "DescribeGlossaries");
        }

        /// <summary>
        /// Query the terminology repository list.
        /// 
        /// Query the termbase list under this application. Pagination, filtering, and sorting are supported.
        /// </summary>
        /// <param name="req"><see cref="DescribeGlossariesRequest"/></param>
        /// <returns><see cref="DescribeGlossariesResponse"/></returns>
        public DescribeGlossariesResponse DescribeGlossariesSync(DescribeGlossariesRequest req)
        {
            return InternalRequestAsync<DescribeGlossariesResponse>(req, "DescribeGlossaries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the terminology entry list.
        /// 
        /// Query specified terminology entries in a termbase. Pagination is supported.
        /// </summary>
        /// <param name="req"><see cref="DescribeGlossaryEntriesRequest"/></param>
        /// <returns><see cref="DescribeGlossaryEntriesResponse"/></returns>
        public Task<DescribeGlossaryEntriesResponse> DescribeGlossaryEntries(DescribeGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<DescribeGlossaryEntriesResponse>(req, "DescribeGlossaryEntries");
        }

        /// <summary>
        /// Query the terminology entry list.
        /// 
        /// Query specified terminology entries in a termbase. Pagination is supported.
        /// </summary>
        /// <param name="req"><see cref="DescribeGlossaryEntriesRequest"/></param>
        /// <returns><see cref="DescribeGlossaryEntriesResponse"/></returns>
        public DescribeGlossaryEntriesResponse DescribeGlossaryEntriesSync(DescribeGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<DescribeGlossaryEntriesResponse>(req, "DescribeGlossaryEntries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Queries the model capability list.
        /// 
        /// This API is used to query the ability list of all models or a specified model with pagination.
        /// </summary>
        /// <param name="req"><see cref="DescribeModelCapabilityListRequest"/></param>
        /// <returns><see cref="DescribeModelCapabilityListResponse"/></returns>
        public Task<DescribeModelCapabilityListResponse> DescribeModelCapabilityList(DescribeModelCapabilityListRequest req)
        {
            return InternalRequestAsync<DescribeModelCapabilityListResponse>(req, "DescribeModelCapabilityList");
        }

        /// <summary>
        /// Queries the model capability list.
        /// 
        /// This API is used to query the ability list of all models or a specified model with pagination.
        /// </summary>
        /// <param name="req"><see cref="DescribeModelCapabilityListRequest"/></param>
        /// <returns><see cref="DescribeModelCapabilityListResponse"/></returns>
        public DescribeModelCapabilityListResponse DescribeModelCapabilityListSync(DescribeModelCapabilityListRequest req)
        {
            return InternalRequestAsync<DescribeModelCapabilityListResponse>(req, "DescribeModelCapabilityList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the model access point list.
        /// 
        /// Display an overview of access points for all online text type models based on the model, support conditional filtering by status, billing mode, and Create Source, and use Offset/Limit for pagination.
        /// </summary>
        /// <param name="req"><see cref="DescribeModelEndpointListRequest"/></param>
        /// <returns><see cref="DescribeModelEndpointListResponse"/></returns>
        public Task<DescribeModelEndpointListResponse> DescribeModelEndpointList(DescribeModelEndpointListRequest req)
        {
            return InternalRequestAsync<DescribeModelEndpointListResponse>(req, "DescribeModelEndpointList");
        }

        /// <summary>
        /// This API is used to query the model access point list.
        /// 
        /// Display an overview of access points for all online text type models based on the model, support conditional filtering by status, billing mode, and Create Source, and use Offset/Limit for pagination.
        /// </summary>
        /// <param name="req"><see cref="DescribeModelEndpointListRequest"/></param>
        /// <returns><see cref="DescribeModelEndpointListResponse"/></returns>
        public DescribeModelEndpointListResponse DescribeModelEndpointListSync(DescribeModelEndpointListRequest req)
        {
            return InternalRequestAsync<DescribeModelEndpointListResponse>(req, "DescribeModelEndpointList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Queries the model list.
        /// 
        /// Support filtering by model ID, model name, and other conditions, with pagination and sorting.
        /// </summary>
        /// <param name="req"><see cref="DescribeModelListRequest"/></param>
        /// <returns><see cref="DescribeModelListResponse"/></returns>
        public Task<DescribeModelListResponse> DescribeModelList(DescribeModelListRequest req)
        {
            return InternalRequestAsync<DescribeModelListResponse>(req, "DescribeModelList");
        }

        /// <summary>
        /// Queries the model list.
        /// 
        /// Support filtering by model ID, model name, and other conditions, with pagination and sorting.
        /// </summary>
        /// <param name="req"><see cref="DescribeModelListRequest"/></param>
        /// <returns><see cref="DescribeModelListResponse"/></returns>
        public DescribeModelListResponse DescribeModelListSync(DescribeModelListRequest req)
        {
            return InternalRequestAsync<DescribeModelListResponse>(req, "DescribeModelList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the TPM and QPM quota upper limits of a specified model.
        /// </summary>
        /// <param name="req"><see cref="DescribeModelQuotaRequest"/></param>
        /// <returns><see cref="DescribeModelQuotaResponse"/></returns>
        public Task<DescribeModelQuotaResponse> DescribeModelQuota(DescribeModelQuotaRequest req)
        {
            return InternalRequestAsync<DescribeModelQuotaResponse>(req, "DescribeModelQuota");
        }

        /// <summary>
        /// Query the TPM and QPM quota upper limits of a specified model.
        /// </summary>
        /// <param name="req"><see cref="DescribeModelQuotaRequest"/></param>
        /// <returns><see cref="DescribeModelQuotaResponse"/></returns>
        public DescribeModelQuotaResponse DescribeModelQuotaSync(DescribeModelQuotaRequest req)
        {
            return InternalRequestAsync<DescribeModelQuotaResponse>(req, "DescribeModelQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the TokenPlan package details.
        /// 
        /// Return the package basic info and the remaining quota of the package.
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanResponse"/></returns>
        public Task<DescribeTokenPlanResponse> DescribeTokenPlan(DescribeTokenPlanRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanResponse>(req, "DescribeTokenPlan");
        }

        /// <summary>
        /// Query the TokenPlan package details.
        /// 
        /// Return the package basic info and the remaining quota of the package.
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanResponse"/></returns>
        public DescribeTokenPlanResponse DescribeTokenPlanSync(DescribeTokenPlanRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanResponse>(req, "DescribeTokenPlan")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query TokenPlan APIKey details.
        /// 
        /// Return the complete APIKey information (including the plaintext key) and the remaining quota of the sub-quota package.
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeyRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeyResponse"/></returns>
        public Task<DescribeTokenPlanApiKeyResponse> DescribeTokenPlanApiKey(DescribeTokenPlanApiKeyRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeyResponse>(req, "DescribeTokenPlanApiKey");
        }

        /// <summary>
        /// Query TokenPlan APIKey details.
        /// 
        /// Return the complete APIKey information (including the plaintext key) and the remaining quota of the sub-quota package.
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeyRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeyResponse"/></returns>
        public DescribeTokenPlanApiKeyResponse DescribeTokenPlanApiKeySync(DescribeTokenPlanApiKeyRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeyResponse>(req, "DescribeTokenPlanApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the list of Token Plan API keys.
        /// 
        /// Returns the API key list under a specified package. Keys are masked. Root accounts can view all keys, while sub-accounts can only view keys created by themselves.
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeyListRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeyListResponse"/></returns>
        public Task<DescribeTokenPlanApiKeyListResponse> DescribeTokenPlanApiKeyList(DescribeTokenPlanApiKeyListRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeyListResponse>(req, "DescribeTokenPlanApiKeyList");
        }

        /// <summary>
        /// Query the list of Token Plan API keys.
        /// 
        /// Returns the API key list under a specified package. Keys are masked. Root accounts can view all keys, while sub-accounts can only view keys created by themselves.
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeyListRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeyListResponse"/></returns>
        public DescribeTokenPlanApiKeyListResponse DescribeTokenPlanApiKeyListSync(DescribeTokenPlanApiKeyListRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeyListResponse>(req, "DescribeTokenPlanApiKeyList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the TokenPlan APIKey (plaintext).
        /// 
        /// Return the plaintext key value of the designated APIKey. Keep it safe.
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeySecretRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeySecretResponse"/></returns>
        public Task<DescribeTokenPlanApiKeySecretResponse> DescribeTokenPlanApiKeySecret(DescribeTokenPlanApiKeySecretRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeySecretResponse>(req, "DescribeTokenPlanApiKeySecret");
        }

        /// <summary>
        /// Query the TokenPlan APIKey (plaintext).
        /// 
        /// Return the plaintext key value of the designated APIKey. Keep it safe.
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeySecretRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeySecretResponse"/></returns>
        public DescribeTokenPlanApiKeySecretResponse DescribeTokenPlanApiKeySecretSync(DescribeTokenPlanApiKeySecretRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeySecretResponse>(req, "DescribeTokenPlanApiKeySecret")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the API call details of TokenPlan APIKey.
        /// 
        /// This API is used to query call details under a package from CLS log service, filter by team_id, and support cursor-based pagination.
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeyUsageDetailRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeyUsageDetailResponse"/></returns>
        public Task<DescribeTokenPlanApiKeyUsageDetailResponse> DescribeTokenPlanApiKeyUsageDetail(DescribeTokenPlanApiKeyUsageDetailRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeyUsageDetailResponse>(req, "DescribeTokenPlanApiKeyUsageDetail");
        }

        /// <summary>
        /// Query the API call details of TokenPlan APIKey.
        /// 
        /// This API is used to query call details under a package from CLS log service, filter by team_id, and support cursor-based pagination.
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeyUsageDetailRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeyUsageDetailResponse"/></returns>
        public DescribeTokenPlanApiKeyUsageDetailResponse DescribeTokenPlanApiKeyUsageDetailSync(DescribeTokenPlanApiKeyUsageDetailRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeyUsageDetailResponse>(req, "DescribeTokenPlanApiKeyUsageDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the list of TokenPlan package options.
        /// 
        /// Supports pagination, filtering, and sorting. Root accounts can view all packages, while sub-accounts can only view packages created by themselves. Returned results include the main limit package details associated with each package in the limit center.
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanListRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanListResponse"/></returns>
        public Task<DescribeTokenPlanListResponse> DescribeTokenPlanList(DescribeTokenPlanListRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanListResponse>(req, "DescribeTokenPlanList");
        }

        /// <summary>
        /// Query the list of TokenPlan package options.
        /// 
        /// Supports pagination, filtering, and sorting. Root accounts can view all packages, while sub-accounts can only view packages created by themselves. Returned results include the main limit package details associated with each package in the limit center.
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanListRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanListResponse"/></returns>
        public DescribeTokenPlanListResponse DescribeTokenPlanListSync(DescribeTokenPlanListRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanListResponse>(req, "DescribeTokenPlanList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the details of a personal edition plan.
        /// 
        /// Queries the status, limit, and renewal information of the personal edition Token Plan package for a specified product type.
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanPersonalPackageRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanPersonalPackageResponse"/></returns>
        public Task<DescribeTokenPlanPersonalPackageResponse> DescribeTokenPlanPersonalPackage(DescribeTokenPlanPersonalPackageRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanPersonalPackageResponse>(req, "DescribeTokenPlanPersonalPackage");
        }

        /// <summary>
        /// Query the details of a personal edition plan.
        /// 
        /// Queries the status, limit, and renewal information of the personal edition Token Plan package for a specified product type.
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanPersonalPackageRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanPersonalPackageResponse"/></returns>
        public DescribeTokenPlanPersonalPackageResponse DescribeTokenPlanPersonalPackageSync(DescribeTokenPlanPersonalPackageRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanPersonalPackageResponse>(req, "DescribeTokenPlanPersonalPackage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the usage ranking list.
        /// 
        /// Metric type
        /// - `tokens` (default): Token usage statistics. Supports Dimension = apikey / endpoint / model.
        /// Returned metrics: TotalToken (total) / InputTotalToken (input) / OutputTotalToken (output) / CacheTotalToken (read cache).
        /// - `search`: Online search usage statistics. Supports Dimension = apikey / endpoint / model.
        /// Returns metrics: SearchRequestCount (search request count) / SearchCount (search engine call count).
        /// - `apikey_usage`: APIKey anchored usage statistics (unfolded by model or access point under an APIKey). Supports Dimension = endpoint / model.
        /// Returned metrics: TotalToken (total tokens) / InputTotalToken (input tokens) / OutputTotalToken (output tokens) / CacheTotalToken (read cache) / RequestCount (request count) / SuccessCount (number of successes).
        /// 
        /// content
        /// -The MetricType field is used to switch metric families, and the response echoes back MetricType and MetricKeys.
        /// -TotalStats: The aggregated value of all objects within the time window.
        /// -PageStats: The aggregated value of the entire segment of objects on the current page.
        /// - TopList: A list of objects sorted by MetricKeys[0] in descending order, including the aggregated value for the entire period and the curve at each time point.
        /// </summary>
        /// <param name="req"><see cref="DescribeUsageRankListRequest"/></param>
        /// <returns><see cref="DescribeUsageRankListResponse"/></returns>
        public Task<DescribeUsageRankListResponse> DescribeUsageRankList(DescribeUsageRankListRequest req)
        {
            return InternalRequestAsync<DescribeUsageRankListResponse>(req, "DescribeUsageRankList");
        }

        /// <summary>
        /// Query the usage ranking list.
        /// 
        /// Metric type
        /// - `tokens` (default): Token usage statistics. Supports Dimension = apikey / endpoint / model.
        /// Returned metrics: TotalToken (total) / InputTotalToken (input) / OutputTotalToken (output) / CacheTotalToken (read cache).
        /// - `search`: Online search usage statistics. Supports Dimension = apikey / endpoint / model.
        /// Returns metrics: SearchRequestCount (search request count) / SearchCount (search engine call count).
        /// - `apikey_usage`: APIKey anchored usage statistics (unfolded by model or access point under an APIKey). Supports Dimension = endpoint / model.
        /// Returned metrics: TotalToken (total tokens) / InputTotalToken (input tokens) / OutputTotalToken (output tokens) / CacheTotalToken (read cache) / RequestCount (request count) / SuccessCount (number of successes).
        /// 
        /// content
        /// -The MetricType field is used to switch metric families, and the response echoes back MetricType and MetricKeys.
        /// -TotalStats: The aggregated value of all objects within the time window.
        /// -PageStats: The aggregated value of the entire segment of objects on the current page.
        /// - TopList: A list of objects sorted by MetricKeys[0] in descending order, including the aggregated value for the entire period and the curve at each time point.
        /// </summary>
        /// <param name="req"><see cref="DescribeUsageRankListRequest"/></param>
        /// <returns><see cref="DescribeUsageRankListResponse"/></returns>
        public DescribeUsageRankListResponse DescribeUsageRankListSync(DescribeUsageRankListRequest req)
        {
            return InternalRequestAsync<DescribeUsageRankListResponse>(req, "DescribeUsageRankList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Update API key binding.
        /// 
        /// Update the binding relationship and binding type of an API key. When BindType is all, Bindings must be empty. When BindType includes custom, Bindings is the bound list.
        /// </summary>
        /// <param name="req"><see cref="ModifyApiKeyBindingsRequest"/></param>
        /// <returns><see cref="ModifyApiKeyBindingsResponse"/></returns>
        public Task<ModifyApiKeyBindingsResponse> ModifyApiKeyBindings(ModifyApiKeyBindingsRequest req)
        {
            return InternalRequestAsync<ModifyApiKeyBindingsResponse>(req, "ModifyApiKeyBindings");
        }

        /// <summary>
        /// Update API key binding.
        /// 
        /// Update the binding relationship and binding type of an API key. When BindType is all, Bindings must be empty. When BindType includes custom, Bindings is the bound list.
        /// </summary>
        /// <param name="req"><see cref="ModifyApiKeyBindingsRequest"/></param>
        /// <returns><see cref="ModifyApiKeyBindingsResponse"/></returns>
        public ModifyApiKeyBindingsResponse ModifyApiKeyBindingsSync(ModifyApiKeyBindingsRequest req)
        {
            return InternalRequestAsync<ModifyApiKeyBindingsResponse>(req, "ModifyApiKeyBindings")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Update API key information.
        /// 
        /// This API is used to update the remark information, IP allowlist, and Token quota of an API key. To modify the quota, the QuotaDesired parameter is recommended. If all optional parameters are not passed, no modification is made.
        /// </summary>
        /// <param name="req"><see cref="ModifyApiKeyInfoRequest"/></param>
        /// <returns><see cref="ModifyApiKeyInfoResponse"/></returns>
        public Task<ModifyApiKeyInfoResponse> ModifyApiKeyInfo(ModifyApiKeyInfoRequest req)
        {
            return InternalRequestAsync<ModifyApiKeyInfoResponse>(req, "ModifyApiKeyInfo");
        }

        /// <summary>
        /// Update API key information.
        /// 
        /// This API is used to update the remark information, IP allowlist, and Token quota of an API key. To modify the quota, the QuotaDesired parameter is recommended. If all optional parameters are not passed, no modification is made.
        /// </summary>
        /// <param name="req"><see cref="ModifyApiKeyInfoRequest"/></param>
        /// <returns><see cref="ModifyApiKeyInfoResponse"/></returns>
        public ModifyApiKeyInfoResponse ModifyApiKeyInfoSync(ModifyApiKeyInfoRequest req)
        {
            return InternalRequestAsync<ModifyApiKeyInfoResponse>(req, "ModifyApiKeyInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Update the enable or disable status of an API key.
        /// </summary>
        /// <param name="req"><see cref="ModifyApiKeyStatusRequest"/></param>
        /// <returns><see cref="ModifyApiKeyStatusResponse"/></returns>
        public Task<ModifyApiKeyStatusResponse> ModifyApiKeyStatus(ModifyApiKeyStatusRequest req)
        {
            return InternalRequestAsync<ModifyApiKeyStatusResponse>(req, "ModifyApiKeyStatus");
        }

        /// <summary>
        /// Update the enable or disable status of an API key.
        /// </summary>
        /// <param name="req"><see cref="ModifyApiKeyStatusRequest"/></param>
        /// <returns><see cref="ModifyApiKeyStatusResponse"/></returns>
        public ModifyApiKeyStatusResponse ModifyApiKeyStatusSync(ModifyApiKeyStatusRequest req)
        {
            return InternalRequestAsync<ModifyApiKeyStatusResponse>(req, "ModifyApiKeyStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Batch modify terminology entries.
        /// 
        /// Batch modify terminology entries in a specified termbase. Up to 200 entries can be modified at a time.
        /// </summary>
        /// <param name="req"><see cref="ModifyGlossaryEntriesRequest"/></param>
        /// <returns><see cref="ModifyGlossaryEntriesResponse"/></returns>
        public Task<ModifyGlossaryEntriesResponse> ModifyGlossaryEntries(ModifyGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<ModifyGlossaryEntriesResponse>(req, "ModifyGlossaryEntries");
        }

        /// <summary>
        /// Batch modify terminology entries.
        /// 
        /// Batch modify terminology entries in a specified termbase. Up to 200 entries can be modified at a time.
        /// </summary>
        /// <param name="req"><see cref="ModifyGlossaryEntriesRequest"/></param>
        /// <returns><see cref="ModifyGlossaryEntriesResponse"/></returns>
        public ModifyGlossaryEntriesResponse ModifyGlossaryEntriesSync(ModifyGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<ModifyGlossaryEntriesResponse>(req, "ModifyGlossaryEntries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Modify the TokenPlan APIKey configuration (gateway focus field).
        /// 
        /// After modification, automatically notify the gateway to update the cache and sync the limit center.
        /// </summary>
        /// <param name="req"><see cref="ModifyTokenPlanApiKeyRequest"/></param>
        /// <returns><see cref="ModifyTokenPlanApiKeyResponse"/></returns>
        public Task<ModifyTokenPlanApiKeyResponse> ModifyTokenPlanApiKey(ModifyTokenPlanApiKeyRequest req)
        {
            return InternalRequestAsync<ModifyTokenPlanApiKeyResponse>(req, "ModifyTokenPlanApiKey");
        }

        /// <summary>
        /// Modify the TokenPlan APIKey configuration (gateway focus field).
        /// 
        /// After modification, automatically notify the gateway to update the cache and sync the limit center.
        /// </summary>
        /// <param name="req"><see cref="ModifyTokenPlanApiKeyRequest"/></param>
        /// <returns><see cref="ModifyTokenPlanApiKeyResponse"/></returns>
        public ModifyTokenPlanApiKeyResponse ModifyTokenPlanApiKeySync(ModifyTokenPlanApiKeyRequest req)
        {
            return InternalRequestAsync<ModifyTokenPlanApiKeyResponse>(req, "ModifyTokenPlanApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Reset the TokenPlan APIKey.
        /// 
        /// Regenerate the key value. The key version increments and the old key expires immediately. The API Key ID remains unchanged. After resetting, the new key can be queried through DescribeTokenPlanApiKeySecret.
        /// </summary>
        /// <param name="req"><see cref="ModifyTokenPlanApiKeySecretRequest"/></param>
        /// <returns><see cref="ModifyTokenPlanApiKeySecretResponse"/></returns>
        public Task<ModifyTokenPlanApiKeySecretResponse> ModifyTokenPlanApiKeySecret(ModifyTokenPlanApiKeySecretRequest req)
        {
            return InternalRequestAsync<ModifyTokenPlanApiKeySecretResponse>(req, "ModifyTokenPlanApiKeySecret");
        }

        /// <summary>
        /// Reset the TokenPlan APIKey.
        /// 
        /// Regenerate the key value. The key version increments and the old key expires immediately. The API Key ID remains unchanged. After resetting, the new key can be queried through DescribeTokenPlanApiKeySecret.
        /// </summary>
        /// <param name="req"><see cref="ModifyTokenPlanApiKeySecretRequest"/></param>
        /// <returns><see cref="ModifyTokenPlanApiKeySecretResponse"/></returns>
        public ModifyTokenPlanApiKeySecretResponse ModifyTokenPlanApiKeySecretSync(ModifyTokenPlanApiKeySecretRequest req)
        {
            return InternalRequestAsync<ModifyTokenPlanApiKeySecretResponse>(req, "ModifyTokenPlanApiKeySecret")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Renew a package.
        /// 
        /// Initiate a renewal order for an existing Token Plan package and complete payment. Return the order ID and associated sub-orders and resource information upon success.
        /// </summary>
        /// <param name="req"><see cref="RenewTokenPlanTeamOrderRequest"/></param>
        /// <returns><see cref="RenewTokenPlanTeamOrderResponse"/></returns>
        public Task<RenewTokenPlanTeamOrderResponse> RenewTokenPlanTeamOrder(RenewTokenPlanTeamOrderRequest req)
        {
            return InternalRequestAsync<RenewTokenPlanTeamOrderResponse>(req, "RenewTokenPlanTeamOrder");
        }

        /// <summary>
        /// Renew a package.
        /// 
        /// Initiate a renewal order for an existing Token Plan package and complete payment. Return the order ID and associated sub-orders and resource information upon success.
        /// </summary>
        /// <param name="req"><see cref="RenewTokenPlanTeamOrderRequest"/></param>
        /// <returns><see cref="RenewTokenPlanTeamOrderResponse"/></returns>
        public RenewTokenPlanTeamOrderResponse RenewTokenPlanTeamOrderSync(RenewTokenPlanTeamOrderRequest req)
        {
            return InternalRequestAsync<RenewTokenPlanTeamOrderResponse>(req, "RenewTokenPlanTeamOrder")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Upgrade the package.
        /// 
        /// Initiate an upgrade order for an existing Token Plan package and complete payment to expand point or token limits. Return the order ID and associated sub-orders and resource information upon success. The new limit must be greater than the current limit.
        /// </summary>
        /// <param name="req"><see cref="UpgradeTokenPlanTeamOrderRequest"/></param>
        /// <returns><see cref="UpgradeTokenPlanTeamOrderResponse"/></returns>
        public Task<UpgradeTokenPlanTeamOrderResponse> UpgradeTokenPlanTeamOrder(UpgradeTokenPlanTeamOrderRequest req)
        {
            return InternalRequestAsync<UpgradeTokenPlanTeamOrderResponse>(req, "UpgradeTokenPlanTeamOrder");
        }

        /// <summary>
        /// Upgrade the package.
        /// 
        /// Initiate an upgrade order for an existing Token Plan package and complete payment to expand point or token limits. Return the order ID and associated sub-orders and resource information upon success. The new limit must be greater than the current limit.
        /// </summary>
        /// <param name="req"><see cref="UpgradeTokenPlanTeamOrderRequest"/></param>
        /// <returns><see cref="UpgradeTokenPlanTeamOrderResponse"/></returns>
        public UpgradeTokenPlanTeamOrderResponse UpgradeTokenPlanTeamOrderSync(UpgradeTokenPlanTeamOrderRequest req)
        {
            return InternalRequestAsync<UpgradeTokenPlanTeamOrderResponse>(req, "UpgradeTokenPlanTeamOrder")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
