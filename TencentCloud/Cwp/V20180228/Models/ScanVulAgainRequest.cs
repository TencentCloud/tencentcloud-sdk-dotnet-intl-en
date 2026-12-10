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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class ScanVulAgainRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Vulnerability event ID string (Multiple entries are separated by English commas.)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventIds")]
        public string EventIds{ get; set; }

        /// <summary>
        /// Recheck machine UUID (Multiple entries are separated by commas.)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uuids")]
        public string Uuids{ get; set; }

        /// <summary>
        /// 0 vulnerabilities, 1 windows patch
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventType")]
        public ulong? EventType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EventIds", this.EventIds);
            this.SetParamSimple(map, prefix + "Uuids", this.Uuids);
            this.SetParamSimple(map, prefix + "EventType", this.EventType);
        }
    }
}

