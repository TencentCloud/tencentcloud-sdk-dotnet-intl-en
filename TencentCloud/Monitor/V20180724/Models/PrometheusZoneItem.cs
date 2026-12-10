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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class PrometheusZoneItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// AZ
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// AZ ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public long? ZoneId{ get; set; }

        /// <summary>
        /// AZ status. Valid values: `0`(Unavailable), `1` (Available).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneState")]
        public long? ZoneState{ get; set; }

        /// <summary>
        /// Region ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionId")]
        public long? RegionId{ get; set; }

        /// <summary>
        /// AZ name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneName")]
        public string ZoneName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "ZoneState", this.ZoneState);
            this.SetParamSimple(map, prefix + "RegionId", this.RegionId);
            this.SetParamSimple(map, prefix + "ZoneName", this.ZoneName);
        }
    }
}

