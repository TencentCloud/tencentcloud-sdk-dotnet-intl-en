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

namespace TencentCloud.Thpc.V20230321
{

   using System.Threading.Tasks;
   using TencentCloud.Thpc.V20230321.Models;

   public class ThpcClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "thpc.intl.tencentcloudapi.com";
       private const string version = "2023-03-21";
       private const string sdkVersion = "SDK_NET_3.0.1444";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public ThpcClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.EN_US })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public ThpcClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// This API is used to create workspaces.
        /// </summary>
        /// <param name="req"><see cref="CreateWorkspacesRequest"/></param>
        /// <returns><see cref="CreateWorkspacesResponse"/></returns>
        public Task<CreateWorkspacesResponse> CreateWorkspaces(CreateWorkspacesRequest req)
        {
            return InternalRequestAsync<CreateWorkspacesResponse>(req, "CreateWorkspaces");
        }

        /// <summary>
        /// This API is used to create workspaces.
        /// </summary>
        /// <param name="req"><see cref="CreateWorkspacesRequest"/></param>
        /// <returns><see cref="CreateWorkspacesResponse"/></returns>
        public CreateWorkspacesResponse CreateWorkspacesSync(CreateWorkspacesRequest req)
        {
            return InternalRequestAsync<CreateWorkspacesResponse>(req, "CreateWorkspaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the workspace list.
        /// </summary>
        /// <param name="req"><see cref="DescribeWorkspacesRequest"/></param>
        /// <returns><see cref="DescribeWorkspacesResponse"/></returns>
        public Task<DescribeWorkspacesResponse> DescribeWorkspaces(DescribeWorkspacesRequest req)
        {
            return InternalRequestAsync<DescribeWorkspacesResponse>(req, "DescribeWorkspaces");
        }

        /// <summary>
        /// This API is used to query the workspace list.
        /// </summary>
        /// <param name="req"><see cref="DescribeWorkspacesRequest"/></param>
        /// <returns><see cref="DescribeWorkspacesResponse"/></returns>
        public DescribeWorkspacesResponse DescribeWorkspacesSync(DescribeWorkspacesRequest req)
        {
            return InternalRequestAsync<DescribeWorkspacesResponse>(req, "DescribeWorkspaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the price of converting pay-as-you-go workspaces to monthly subscription. It does not create orders or change resources.
        /// </summary>
        /// <param name="req"><see cref="InquirePriceModifyWorkspacesChargeTypeRequest"/></param>
        /// <returns><see cref="InquirePriceModifyWorkspacesChargeTypeResponse"/></returns>
        public Task<InquirePriceModifyWorkspacesChargeTypeResponse> InquirePriceModifyWorkspacesChargeType(InquirePriceModifyWorkspacesChargeTypeRequest req)
        {
            return InternalRequestAsync<InquirePriceModifyWorkspacesChargeTypeResponse>(req, "InquirePriceModifyWorkspacesChargeType");
        }

        /// <summary>
        /// This API is used to query the price of converting pay-as-you-go workspaces to monthly subscription. It does not create orders or change resources.
        /// </summary>
        /// <param name="req"><see cref="InquirePriceModifyWorkspacesChargeTypeRequest"/></param>
        /// <returns><see cref="InquirePriceModifyWorkspacesChargeTypeResponse"/></returns>
        public InquirePriceModifyWorkspacesChargeTypeResponse InquirePriceModifyWorkspacesChargeTypeSync(InquirePriceModifyWorkspacesChargeTypeRequest req)
        {
            return InternalRequestAsync<InquirePriceModifyWorkspacesChargeTypeResponse>(req, "InquirePriceModifyWorkspacesChargeType")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify workspace attributes. Currently, only the workspace name can be modified.
        /// </summary>
        /// <param name="req"><see cref="ModifyWorkspacesAttributeRequest"/></param>
        /// <returns><see cref="ModifyWorkspacesAttributeResponse"/></returns>
        public Task<ModifyWorkspacesAttributeResponse> ModifyWorkspacesAttribute(ModifyWorkspacesAttributeRequest req)
        {
            return InternalRequestAsync<ModifyWorkspacesAttributeResponse>(req, "ModifyWorkspacesAttribute");
        }

        /// <summary>
        /// This API is used to modify workspace attributes. Currently, only the workspace name can be modified.
        /// </summary>
        /// <param name="req"><see cref="ModifyWorkspacesAttributeRequest"/></param>
        /// <returns><see cref="ModifyWorkspacesAttributeResponse"/></returns>
        public ModifyWorkspacesAttributeResponse ModifyWorkspacesAttributeSync(ModifyWorkspacesAttributeRequest req)
        {
            return InternalRequestAsync<ModifyWorkspacesAttributeResponse>(req, "ModifyWorkspacesAttribute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to submit an order for converting a pay-as-you-go workspace to monthly subscription. Only workspaces in the ONLINE state with the POSTPAID_BY_HOUR billing mode are supported.
        /// </summary>
        /// <param name="req"><see cref="ModifyWorkspacesChargeTypeRequest"/></param>
        /// <returns><see cref="ModifyWorkspacesChargeTypeResponse"/></returns>
        public Task<ModifyWorkspacesChargeTypeResponse> ModifyWorkspacesChargeType(ModifyWorkspacesChargeTypeRequest req)
        {
            return InternalRequestAsync<ModifyWorkspacesChargeTypeResponse>(req, "ModifyWorkspacesChargeType");
        }

        /// <summary>
        /// This API is used to submit an order for converting a pay-as-you-go workspace to monthly subscription. Only workspaces in the ONLINE state with the POSTPAID_BY_HOUR billing mode are supported.
        /// </summary>
        /// <param name="req"><see cref="ModifyWorkspacesChargeTypeRequest"/></param>
        /// <returns><see cref="ModifyWorkspacesChargeTypeResponse"/></returns>
        public ModifyWorkspacesChargeTypeResponse ModifyWorkspacesChargeTypeSync(ModifyWorkspacesChargeTypeRequest req)
        {
            return InternalRequestAsync<ModifyWorkspacesChargeTypeResponse>(req, "ModifyWorkspacesChargeType")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the attributes of a workspace. Currently, only the name of a workspace can be modified.
        /// </summary>
        /// <param name="req"><see cref="ModifyWorkspacesRenewFlagRequest"/></param>
        /// <returns><see cref="ModifyWorkspacesRenewFlagResponse"/></returns>
        public Task<ModifyWorkspacesRenewFlagResponse> ModifyWorkspacesRenewFlag(ModifyWorkspacesRenewFlagRequest req)
        {
            return InternalRequestAsync<ModifyWorkspacesRenewFlagResponse>(req, "ModifyWorkspacesRenewFlag");
        }

        /// <summary>
        /// This API is used to modify the attributes of a workspace. Currently, only the name of a workspace can be modified.
        /// </summary>
        /// <param name="req"><see cref="ModifyWorkspacesRenewFlagRequest"/></param>
        /// <returns><see cref="ModifyWorkspacesRenewFlagResponse"/></returns>
        public ModifyWorkspacesRenewFlagResponse ModifyWorkspacesRenewFlagSync(ModifyWorkspacesRenewFlagRequest req)
        {
            return InternalRequestAsync<ModifyWorkspacesRenewFlagResponse>(req, "ModifyWorkspacesRenewFlag")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to actively return workspaces.
        /// </summary>
        /// <param name="req"><see cref="TerminateWorkspacesRequest"/></param>
        /// <returns><see cref="TerminateWorkspacesResponse"/></returns>
        public Task<TerminateWorkspacesResponse> TerminateWorkspaces(TerminateWorkspacesRequest req)
        {
            return InternalRequestAsync<TerminateWorkspacesResponse>(req, "TerminateWorkspaces");
        }

        /// <summary>
        /// This API is used to actively return workspaces.
        /// </summary>
        /// <param name="req"><see cref="TerminateWorkspacesRequest"/></param>
        /// <returns><see cref="TerminateWorkspacesResponse"/></returns>
        public TerminateWorkspacesResponse TerminateWorkspacesSync(TerminateWorkspacesRequest req)
        {
            return InternalRequestAsync<TerminateWorkspacesResponse>(req, "TerminateWorkspaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
