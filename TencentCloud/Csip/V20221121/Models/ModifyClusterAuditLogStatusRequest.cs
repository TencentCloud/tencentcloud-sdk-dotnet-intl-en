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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ModifyClusterAuditLogStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Audit log switch
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditLogSwitch")]
        public bool? AuditLogSwitch{ get; set; }

        /// <summary>
        /// Cluster asset id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterAssetId")]
        public string ClusterAssetId{ get; set; }

        /// <summary>
        /// Group Account Member ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// Member ID of the Called Group Account
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperatedMemberId")]
        public string[] OperatedMemberId{ get; set; }

        /// <summary>
        /// List of cluster CA certificate MD5 values, which uniquely identify a cluster. Supports modification of one or more clusters at a time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterCaMD5List")]
        public string[] ClusterCaMD5List{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AuditLogSwitch", this.AuditLogSwitch);
            this.SetParamSimple(map, prefix + "ClusterAssetId", this.ClusterAssetId);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamArraySimple(map, prefix + "OperatedMemberId.", this.OperatedMemberId);
            this.SetParamArraySimple(map, prefix + "ClusterCaMD5List.", this.ClusterCaMD5List);
        }
    }
}

