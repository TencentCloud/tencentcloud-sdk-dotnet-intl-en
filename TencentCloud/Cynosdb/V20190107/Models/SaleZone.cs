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

    public class SaleZone : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Availability zone name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// Availability zone numeric ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public long? ZoneId{ get; set; }

        /// <summary>
        /// AZ Chinese name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneZh")]
        public string ZoneZh{ get; set; }

        /// <summary>
        /// Whether serverless cluster is supported<br>
        /// 0: not supported
        /// 1: Support
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportServerless")]
        public long? IsSupportServerless{ get; set; }

        /// <summary>
        /// Whether a general cluster is supported
        /// 0: not supported
        /// 1: Support
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportNormal")]
        public long? IsSupportNormal{ get; set; }

        /// <summary>
        /// Physical zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhysicalZone")]
        public string PhysicalZone{ get; set; }

        /// <summary>
        /// Whether the user has AZ permissions
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasPermission")]
        public bool? HasPermission{ get; set; }

        /// <summary>
        /// Whether it is an all-link RDMA availability zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsWholeRdmaZone")]
        public string IsWholeRdmaZone{ get; set; }

        /// <summary>
        /// Whether new cluster purchase is allowed in the current AZ. 1: allowed, 0: not allowed
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportCreateCluster")]
        public long? IsSupportCreateCluster{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "ZoneZh", this.ZoneZh);
            this.SetParamSimple(map, prefix + "IsSupportServerless", this.IsSupportServerless);
            this.SetParamSimple(map, prefix + "IsSupportNormal", this.IsSupportNormal);
            this.SetParamSimple(map, prefix + "PhysicalZone", this.PhysicalZone);
            this.SetParamSimple(map, prefix + "HasPermission", this.HasPermission);
            this.SetParamSimple(map, prefix + "IsWholeRdmaZone", this.IsWholeRdmaZone);
            this.SetParamSimple(map, prefix + "IsSupportCreateCluster", this.IsSupportCreateCluster);
        }
    }
}

