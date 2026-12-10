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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class ProxyEndPointConfigInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// VPC network ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqueVpcId")]
        public string UniqueVpcId{ get; set; }

        /// <summary>
        /// Subnet ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqueSubnetId")]
        public string UniqueSubnetId{ get; set; }

        /// <summary>
        /// Security group id array
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }

        /// <summary>
        /// Weight mode: system: system-assigned, custom: customization
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeightMode")]
        public string WeightMode{ get; set; }

        /// <summary>
        /// Whether to automatically add a read-only instance. yes: add automatically; no: do not add automatically
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoAddRo")]
        public string AutoAddRo{ get; set; }

        /// <summary>
        /// Read-write attribute. Available values: READWRITE, READONLY
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RwType")]
        public string RwType{ get; set; }

        /// <summary>
        /// Weight information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceNameWeights")]
        public InstanceNameWeight[] InstanceNameWeights{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UniqueVpcId", this.UniqueVpcId);
            this.SetParamSimple(map, prefix + "UniqueSubnetId", this.UniqueSubnetId);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
            this.SetParamSimple(map, prefix + "WeightMode", this.WeightMode);
            this.SetParamSimple(map, prefix + "AutoAddRo", this.AutoAddRo);
            this.SetParamSimple(map, prefix + "RwType", this.RwType);
            this.SetParamArrayObj(map, prefix + "InstanceNameWeights.", this.InstanceNameWeights);
        }
    }
}

