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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class NetworkAuditRecord : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cluster ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// Cluster name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// Cluster region
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// Action
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// Operator
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operation")]
        public string Operation{ get; set; }

        /// <summary>
        /// Policy name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkPolicyName")]
        public string NetworkPolicyName{ get; set; }

        /// <summary>
        /// Operation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationTime")]
        public string OperationTime{ get; set; }

        /// <summary>
        /// Operator App ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public long? AppId{ get; set; }

        /// <summary>
        /// Operator UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// Policy ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyId")]
        public ulong? PolicyId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "Operation", this.Operation);
            this.SetParamSimple(map, prefix + "NetworkPolicyName", this.NetworkPolicyName);
            this.SetParamSimple(map, prefix + "OperationTime", this.OperationTime);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "PolicyId", this.PolicyId);
        }
    }
}

