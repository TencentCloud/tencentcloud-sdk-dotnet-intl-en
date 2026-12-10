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

namespace TencentCloud.Sqlserver.V20180328.Models
{
    using System.Collections.Generic;

    public class ModifyDBInstanceNetworkRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// ID of the new VPC.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewVpcId")]
        public string NewVpcId{ get; set; }

        /// <summary>
        /// ID of the new subnet.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewSubnetId")]
        public string NewSubnetId{ get; set; }

        /// <summary>
        /// Retention period (in hours) of the original VIP. Value range: `0-168`. Default value: `0`, indicating the original VIP is released immediately.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldIpRetainTime")]
        public long? OldIpRetainTime{ get; set; }

        /// <summary>
        /// New VIP.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vip")]
        public string Vip{ get; set; }

        /// <summary>
        /// Target node. 0 - modify the primary node network; 1 - modify the secondary node network. The default value is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DRNetwork")]
        public ulong? DRNetwork{ get; set; }

        /// <summary>
        /// Secondary server resource ID. It is required when DRNetwork = 1.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DrInstanceId")]
        public string DrInstanceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "NewVpcId", this.NewVpcId);
            this.SetParamSimple(map, prefix + "NewSubnetId", this.NewSubnetId);
            this.SetParamSimple(map, prefix + "OldIpRetainTime", this.OldIpRetainTime);
            this.SetParamSimple(map, prefix + "Vip", this.Vip);
            this.SetParamSimple(map, prefix + "DRNetwork", this.DRNetwork);
            this.SetParamSimple(map, prefix + "DrInstanceId", this.DrInstanceId);
        }
    }
}

