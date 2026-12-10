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

namespace TencentCloud.Antiddos.V20250903
{

   using System.Threading.Tasks;
   using TencentCloud.Antiddos.V20250903.Models;

   public class AntiddosClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "antiddos.intl.tencentcloudapi.com";
       private const string version = "2025-09-03";
       private const string sdkVersion = "SDK_NET_3.0.1444";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public AntiddosClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.EN_US })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public AntiddosClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// <p>This API is used to create a DDoS Defender protection instance.</p><p>A protection instance is the basic unit that carries protection policies and protected resources in DDoS Defender. After creation, you can configure protection policies in the instance and bind cloud resources that need protection.</p><p><strong>Prerequisites:</strong> The current Tencent Cloud root account has subscribed to a DDoS Defender plan. For details, see <a href="https://www.tencentcloud.com/document/product/297/137989?from_cn_redirect=1">Purchase Guide</a>.</p>
        /// </summary>
        /// <param name="req"><see cref="CreateProtectionRequest"/></param>
        /// <returns><see cref="CreateProtectionResponse"/></returns>
        public Task<CreateProtectionResponse> CreateProtection(CreateProtectionRequest req)
        {
            return InternalRequestAsync<CreateProtectionResponse>(req, "CreateProtection");
        }

        /// <summary>
        /// <p>This API is used to create a DDoS Defender protection instance.</p><p>A protection instance is the basic unit that carries protection policies and protected resources in DDoS Defender. After creation, you can configure protection policies in the instance and bind cloud resources that need protection.</p><p><strong>Prerequisites:</strong> The current Tencent Cloud root account has subscribed to a DDoS Defender plan. For details, see <a href="https://www.tencentcloud.com/document/product/297/137989?from_cn_redirect=1">Purchase Guide</a>.</p>
        /// </summary>
        /// <param name="req"><see cref="CreateProtectionRequest"/></param>
        /// <returns><see cref="CreateProtectionResponse"/></returns>
        public CreateProtectionResponse CreateProtectionSync(CreateProtectionRequest req)
        {
            return InternalRequestAsync<CreateProtectionResponse>(req, "CreateProtection")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>This API is used to delete a protection instance.</p>
        /// <p>After deletion, the protection instance and its bound protection policies will no longer take effect. Ensure that no protected resources are in use in the protection instance, or rebind the protected resources to another protection instance in advance.</p>
        /// </summary>
        /// <param name="req"><see cref="DeleteProtectionRequest"/></param>
        /// <returns><see cref="DeleteProtectionResponse"/></returns>
        public Task<DeleteProtectionResponse> DeleteProtection(DeleteProtectionRequest req)
        {
            return InternalRequestAsync<DeleteProtectionResponse>(req, "DeleteProtection");
        }

        /// <summary>
        /// <p>This API is used to delete a protection instance.</p>
        /// <p>After deletion, the protection instance and its bound protection policies will no longer take effect. Ensure that no protected resources are in use in the protection instance, or rebind the protected resources to another protection instance in advance.</p>
        /// </summary>
        /// <param name="req"><see cref="DeleteProtectionRequest"/></param>
        /// <returns><see cref="DeleteProtectionResponse"/></returns>
        public DeleteProtectionResponse DeleteProtectionSync(DeleteProtectionRequest req)
        {
            return InternalRequestAsync<DeleteProtectionResponse>(req, "DeleteProtection")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query block unblock records and unblocking quota info.
        /// </summary>
        /// <param name="req"><see cref="DescribeDDoSBlockRecordsRequest"/></param>
        /// <returns><see cref="DescribeDDoSBlockRecordsResponse"/></returns>
        public Task<DescribeDDoSBlockRecordsResponse> DescribeDDoSBlockRecords(DescribeDDoSBlockRecordsRequest req)
        {
            return InternalRequestAsync<DescribeDDoSBlockRecordsResponse>(req, "DescribeDDoSBlockRecords");
        }

        /// <summary>
        /// Query block unblock records and unblocking quota info.
        /// </summary>
        /// <param name="req"><see cref="DescribeDDoSBlockRecordsRequest"/></param>
        /// <returns><see cref="DescribeDDoSBlockRecordsResponse"/></returns>
        public DescribeDDoSBlockRecordsResponse DescribeDDoSBlockRecordsSync(DescribeDDoSBlockRecordsRequest req)
        {
            return InternalRequestAsync<DescribeDDoSBlockRecordsResponse>(req, "DescribeDDoSBlockRecords")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>This API is used to query the details of L3/4 DDoS protection policies under a protection instance by instance ID.</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeDDoSProtectionPolicyRequest"/></param>
        /// <returns><see cref="DescribeDDoSProtectionPolicyResponse"/></returns>
        public Task<DescribeDDoSProtectionPolicyResponse> DescribeDDoSProtectionPolicy(DescribeDDoSProtectionPolicyRequest req)
        {
            return InternalRequestAsync<DescribeDDoSProtectionPolicyResponse>(req, "DescribeDDoSProtectionPolicy");
        }

        /// <summary>
        /// <p>This API is used to query the details of L3/4 DDoS protection policies under a protection instance by instance ID.</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeDDoSProtectionPolicyRequest"/></param>
        /// <returns><see cref="DescribeDDoSProtectionPolicyResponse"/></returns>
        public DescribeDDoSProtectionPolicyResponse DescribeDDoSProtectionPolicySync(DescribeDDoSProtectionPolicyRequest req)
        {
            return InternalRequestAsync<DescribeDDoSProtectionPolicyResponse>(req, "DescribeDDoSProtectionPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>This API is used to query the protected resources bound to a protection instance by the protection instance ID. Pagination and filtering by resource type are supported.</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeProtectionResourcesRequest"/></param>
        /// <returns><see cref="DescribeProtectionResourcesResponse"/></returns>
        public Task<DescribeProtectionResourcesResponse> DescribeProtectionResources(DescribeProtectionResourcesRequest req)
        {
            return InternalRequestAsync<DescribeProtectionResourcesResponse>(req, "DescribeProtectionResources");
        }

        /// <summary>
        /// <p>This API is used to query the protected resources bound to a protection instance by the protection instance ID. Pagination and filtering by resource type are supported.</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeProtectionResourcesRequest"/></param>
        /// <returns><see cref="DescribeProtectionResourcesResponse"/></returns>
        public DescribeProtectionResourcesResponse DescribeProtectionResourcesSync(DescribeProtectionResourcesRequest req)
        {
            return InternalRequestAsync<DescribeProtectionResourcesResponse>(req, "DescribeProtectionResources")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>This API is used to query the DDoS Defender protection instances that the current account has permission to access by filter conditions, with pagination supported.</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeProtectionsRequest"/></param>
        /// <returns><see cref="DescribeProtectionsResponse"/></returns>
        public Task<DescribeProtectionsResponse> DescribeProtections(DescribeProtectionsRequest req)
        {
            return InternalRequestAsync<DescribeProtectionsResponse>(req, "DescribeProtections");
        }

        /// <summary>
        /// <p>This API is used to query the DDoS Defender protection instances that the current account has permission to access by filter conditions, with pagination supported.</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeProtectionsRequest"/></param>
        /// <returns><see cref="DescribeProtectionsResponse"/></returns>
        public DescribeProtectionsResponse DescribeProtectionsSync(DescribeProtectionsRequest req)
        {
            return InternalRequestAsync<DescribeProtectionsResponse>(req, "DescribeProtections")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>This API is used to query the DDoS Defender protection instance currently bound to a cloud resource by the six-segment resource format.</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceProtectionsRequest"/></param>
        /// <returns><see cref="DescribeResourceProtectionsResponse"/></returns>
        public Task<DescribeResourceProtectionsResponse> DescribeResourceProtections(DescribeResourceProtectionsRequest req)
        {
            return InternalRequestAsync<DescribeResourceProtectionsResponse>(req, "DescribeResourceProtections");
        }

        /// <summary>
        /// <p>This API is used to query the DDoS Defender protection instance currently bound to a cloud resource by the six-segment resource format.</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceProtectionsRequest"/></param>
        /// <returns><see cref="DescribeResourceProtectionsResponse"/></returns>
        public DescribeResourceProtectionsResponse DescribeResourceProtectionsSync(DescribeResourceProtectionsRequest req)
        {
            return InternalRequestAsync<DescribeResourceProtectionsResponse>(req, "DescribeResourceProtections")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>This API is used to modify the L3/4 DDoS protection policy of a protection instance by the protection instance ID.</p>
        /// </summary>
        /// <param name="req"><see cref="ModifyDDoSProtectionPolicyRequest"/></param>
        /// <returns><see cref="ModifyDDoSProtectionPolicyResponse"/></returns>
        public Task<ModifyDDoSProtectionPolicyResponse> ModifyDDoSProtectionPolicy(ModifyDDoSProtectionPolicyRequest req)
        {
            return InternalRequestAsync<ModifyDDoSProtectionPolicyResponse>(req, "ModifyDDoSProtectionPolicy");
        }

        /// <summary>
        /// <p>This API is used to modify the L3/4 DDoS protection policy of a protection instance by the protection instance ID.</p>
        /// </summary>
        /// <param name="req"><see cref="ModifyDDoSProtectionPolicyRequest"/></param>
        /// <returns><see cref="ModifyDDoSProtectionPolicyResponse"/></returns>
        public ModifyDDoSProtectionPolicyResponse ModifyDDoSProtectionPolicySync(ModifyDDoSProtectionPolicyRequest req)
        {
            return InternalRequestAsync<ModifyDDoSProtectionPolicyResponse>(req, "ModifyDDoSProtectionPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify a protection instance. You can modify the name of the protection instance.
        /// </summary>
        /// <param name="req"><see cref="ModifyProtectionRequest"/></param>
        /// <returns><see cref="ModifyProtectionResponse"/></returns>
        public Task<ModifyProtectionResponse> ModifyProtection(ModifyProtectionRequest req)
        {
            return InternalRequestAsync<ModifyProtectionResponse>(req, "ModifyProtection");
        }

        /// <summary>
        /// This API is used to modify a protection instance. You can modify the name of the protection instance.
        /// </summary>
        /// <param name="req"><see cref="ModifyProtectionRequest"/></param>
        /// <returns><see cref="ModifyProtectionResponse"/></returns>
        public ModifyProtectionResponse ModifyProtectionSync(ModifyProtectionRequest req)
        {
            return InternalRequestAsync<ModifyProtectionResponse>(req, "ModifyProtection")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>This API is used to modify the protected resources of a protection instance.</p><p>This API is used to add, replace, or remove protected resources (that is, cloud resources bound to the instance for protection) in a protection instance.</p>
        /// </summary>
        /// <param name="req"><see cref="ModifyProtectionResourceRequest"/></param>
        /// <returns><see cref="ModifyProtectionResourceResponse"/></returns>
        public Task<ModifyProtectionResourceResponse> ModifyProtectionResource(ModifyProtectionResourceRequest req)
        {
            return InternalRequestAsync<ModifyProtectionResourceResponse>(req, "ModifyProtectionResource");
        }

        /// <summary>
        /// <p>This API is used to modify the protected resources of a protection instance.</p><p>This API is used to add, replace, or remove protected resources (that is, cloud resources bound to the instance for protection) in a protection instance.</p>
        /// </summary>
        /// <param name="req"><see cref="ModifyProtectionResourceRequest"/></param>
        /// <returns><see cref="ModifyProtectionResourceResponse"/></returns>
        public ModifyProtectionResourceResponse ModifyProtectionResourceSync(ModifyProtectionResourceRequest req)
        {
            return InternalRequestAsync<ModifyProtectionResourceResponse>(req, "ModifyProtectionResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Apply for unblocking resources. You can obtain the unblocking status of resources through the DescribeDDoSBlockRecords API.
        /// </summary>
        /// <param name="req"><see cref="UnblockResourcesRequest"/></param>
        /// <returns><see cref="UnblockResourcesResponse"/></returns>
        public Task<UnblockResourcesResponse> UnblockResources(UnblockResourcesRequest req)
        {
            return InternalRequestAsync<UnblockResourcesResponse>(req, "UnblockResources");
        }

        /// <summary>
        /// Apply for unblocking resources. You can obtain the unblocking status of resources through the DescribeDDoSBlockRecords API.
        /// </summary>
        /// <param name="req"><see cref="UnblockResourcesRequest"/></param>
        /// <returns><see cref="UnblockResourcesResponse"/></returns>
        public UnblockResourcesResponse UnblockResourcesSync(UnblockResourcesRequest req)
        {
            return InternalRequestAsync<UnblockResourcesResponse>(req, "UnblockResources")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
