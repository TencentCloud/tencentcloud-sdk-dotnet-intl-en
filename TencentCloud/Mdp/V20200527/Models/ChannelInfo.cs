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

namespace TencentCloud.Mdp.V20200527.Models
{
    using System.Collections.Generic;

    public class ChannelInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Channel ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// Channel name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Channel protocol.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// Channel input and output.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Points")]
        public PointInfo Points{ get; set; }

        /// <summary>
        /// Cache configuration
        /// Note: this field may return `null`, indicating that no valid value was found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheInfo")]
        [System.Obsolete]
        public CacheInfo CacheInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamObj(map, prefix + "Points.", this.Points);
            this.SetParamObj(map, prefix + "CacheInfo.", this.CacheInfo);
        }
    }
}

