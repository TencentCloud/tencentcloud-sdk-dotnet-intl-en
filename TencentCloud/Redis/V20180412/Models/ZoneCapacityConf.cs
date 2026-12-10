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

namespace TencentCloud.Redis.V20180412.Models
{
    using System.Collections.Generic;

    public class ZoneCapacityConf : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// AZ ID, such as ap-guangzhou-3
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// Availability zone name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneName")]
        public string ZoneName{ get; set; }

        /// <summary>
        /// Whether the AZ is sold out.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSaleout")]
        public bool? IsSaleout{ get; set; }

        /// <summary>
        /// Whether the default AZ is used.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefault")]
        public bool? IsDefault{ get; set; }

        /// <summary>
        /// Network type.
        /// 
        /// - basenet: basic network.
        /// - vpcnet: VPC.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetWorkType")]
        public string[] NetWorkType{ get; set; }

        /// <summary>
        /// Information of an AZ, such as product specifications in it
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductSet")]
        public ProductConf[] ProductSet{ get; set; }

        /// <summary>
        /// AZ ID, such as 100003
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldZoneId")]
        public long? OldZoneId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "ZoneName", this.ZoneName);
            this.SetParamSimple(map, prefix + "IsSaleout", this.IsSaleout);
            this.SetParamSimple(map, prefix + "IsDefault", this.IsDefault);
            this.SetParamArraySimple(map, prefix + "NetWorkType.", this.NetWorkType);
            this.SetParamArrayObj(map, prefix + "ProductSet.", this.ProductSet);
            this.SetParamSimple(map, prefix + "OldZoneId", this.OldZoneId);
        }
    }
}

