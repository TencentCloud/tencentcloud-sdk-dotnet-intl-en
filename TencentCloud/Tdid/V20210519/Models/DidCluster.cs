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

namespace TencentCloud.Tdid.V20210519.Models
{
    using System.Collections.Generic;

    public class DidCluster : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The chain ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChainId")]
        public ulong? ChainId{ get; set; }

        /// <summary>
        /// The chain name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChainName")]
        public string ChainName{ get; set; }

        /// <summary>
        /// The number of organizations.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgencyCount")]
        public ulong? AgencyCount{ get; set; }

        /// <summary>
        /// The consortium ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsortiumId")]
        public ulong? ConsortiumId{ get; set; }

        /// <summary>
        /// The creation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// The expiration time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// The network status.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChainStatus")]
        public ulong? ChainStatus{ get; set; }

        /// <summary>
        /// The resource ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// The network ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// The consortium name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsortiumName")]
        public string ConsortiumName{ get; set; }

        /// <summary>
        /// The organization ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgencyId")]
        public ulong? AgencyId{ get; set; }

        /// <summary>
        /// Whether auto-renewal is enabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRenewFlag")]
        public ulong? AutoRenewFlag{ get; set; }

        /// <summary>
        /// The total number of network nodes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalNetworkNode")]
        public ulong? TotalNetworkNode{ get; set; }

        /// <summary>
        /// The number of nodes of the current organization.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCreateNode")]
        public ulong? TotalCreateNode{ get; set; }

        /// <summary>
        /// The total number of groups.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalGroups")]
        public ulong? TotalGroups{ get; set; }

        /// <summary>
        /// The total number of DIDs.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DidCount")]
        public ulong? DidCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ChainId", this.ChainId);
            this.SetParamSimple(map, prefix + "ChainName", this.ChainName);
            this.SetParamSimple(map, prefix + "AgencyCount", this.AgencyCount);
            this.SetParamSimple(map, prefix + "ConsortiumId", this.ConsortiumId);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "ChainStatus", this.ChainStatus);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ConsortiumName", this.ConsortiumName);
            this.SetParamSimple(map, prefix + "AgencyId", this.AgencyId);
            this.SetParamSimple(map, prefix + "AutoRenewFlag", this.AutoRenewFlag);
            this.SetParamSimple(map, prefix + "TotalNetworkNode", this.TotalNetworkNode);
            this.SetParamSimple(map, prefix + "TotalCreateNode", this.TotalCreateNode);
            this.SetParamSimple(map, prefix + "TotalGroups", this.TotalGroups);
            this.SetParamSimple(map, prefix + "DidCount", this.DidCount);
        }
    }
}

