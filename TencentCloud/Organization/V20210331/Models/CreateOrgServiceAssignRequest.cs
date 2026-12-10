/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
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

namespace TencentCloud.Organization.V20210331.Models
{
    using System.Collections.Generic;

    public class CreateOrgServiceAssignRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Uin list of the delegated admins, including up to 20 items.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberUins")]
        public long?[] MemberUins{ get; set; }

        /// <summary>
        /// Group service ID. either this or group service product identifier is required. can be obtained through ListOrganizationService (https://www.tencentcloud.com/document/product/850/109561?from_cn_redirect=1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public ulong? ServiceId{ get; set; }

        /// <summary>
        /// Group service product identifier. either this or group service ID is required. can be obtained through ListOrganizationService (https://www.tencentcloud.com/document/product/850/109561?from_cn_redirect=1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// Management scope of the delegated admin. Valid values: 1 (all members), 2 (partial members). Default value: 1.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManagementScope")]
        public ulong? ManagementScope{ get; set; }

        /// <summary>
        /// Uin list of the managed members. This parameter is valid when ManagementScope is 2.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManagementScopeUins")]
        public long?[] ManagementScopeUins{ get; set; }

        /// <summary>
        /// ID list of the managed departments. This parameter is valid when ManagementScope is 2.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManagementScopeNodeIds")]
        public long?[] ManagementScopeNodeIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "MemberUins.", this.MemberUins);
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamSimple(map, prefix + "ManagementScope", this.ManagementScope);
            this.SetParamArraySimple(map, prefix + "ManagementScopeUins.", this.ManagementScopeUins);
            this.SetParamArraySimple(map, prefix + "ManagementScopeNodeIds.", this.ManagementScopeNodeIds);
        }
    }
}

