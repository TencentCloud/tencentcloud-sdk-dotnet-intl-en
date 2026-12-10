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

namespace TencentCloud.Teo.V20220106.Models
{
    using System.Collections.Generic;

    public class CreateOriginGroupRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Name of the origin group
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginName")]
        public string OriginName{ get; set; }

        /// <summary>
        /// Origin-pull configuration type. This field is required when `OriginType=self`.
        /// `area`: Origin-pull by region
        /// `weight`: Origin-pull by weight
        /// When `OriginType=third_party/cos`, it can be left empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Origin records
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Record")]
        public OriginRecord[] Record{ get; set; }

        /// <summary>
        /// ID of the site
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// Origin type
        /// `self`: Customer origin
        /// `third_party`: Third-party origin
        /// `cos`: Tencent Cloud COS origin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginType")]
        public string OriginType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OriginName", this.OriginName);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "Record.", this.Record);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "OriginType", this.OriginType);
        }
    }
}

