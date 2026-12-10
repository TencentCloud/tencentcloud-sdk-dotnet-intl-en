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

    public class OrderDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Resource ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceID")]
        public string ResourceID{ get; set; }

        /// <summary>
        /// <p>Billing item</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InquireKey")]
        public string InquireKey{ get; set; }

        /// <summary>
        /// <p>Order status</p><ul><li>1: normal</li><li>2: isolation period</li><li>3: terminated</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>Order type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public ulong? SourceType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceID", this.ResourceID);
            this.SetParamSimple(map, prefix + "InquireKey", this.InquireKey);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
        }
    }
}

