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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class RoVipInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// VIP status of the read-only instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoVipStatus")]
        public long? RoVipStatus{ get; set; }

        /// <summary>
        /// VPC subnet of the read-only instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoSubnetId")]
        public long? RoSubnetId{ get; set; }

        /// <summary>
        /// VPC of the read-only instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoVpcId")]
        public long? RoVpcId{ get; set; }

        /// <summary>
        /// VIP port number of the read-only instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoVport")]
        public long? RoVport{ get; set; }

        /// <summary>
        /// VIP of the read-only instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoVip")]
        public string RoVip{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RoVipStatus", this.RoVipStatus);
            this.SetParamSimple(map, prefix + "RoSubnetId", this.RoSubnetId);
            this.SetParamSimple(map, prefix + "RoVpcId", this.RoVpcId);
            this.SetParamSimple(map, prefix + "RoVport", this.RoVport);
            this.SetParamSimple(map, prefix + "RoVip", this.RoVip);
        }
    }
}

