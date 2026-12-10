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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class CdnPlayStatData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Time point in the format of `yyyy-mm-dd HH:MM:SS`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public string Time{ get; set; }

        /// <summary>
        /// Bandwidth in Mbps.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bandwidth")]
        public float? Bandwidth{ get; set; }

        /// <summary>
        /// Traffic in MB.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Flux")]
        public float? Flux{ get; set; }

        /// <summary>
        /// Number of new requests.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Request")]
        public ulong? Request{ get; set; }

        /// <summary>
        /// Number of concurrent connections.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Online")]
        public ulong? Online{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Time", this.Time);
            this.SetParamSimple(map, prefix + "Bandwidth", this.Bandwidth);
            this.SetParamSimple(map, prefix + "Flux", this.Flux);
            this.SetParamSimple(map, prefix + "Request", this.Request);
            this.SetParamSimple(map, prefix + "Online", this.Online);
        }
    }
}

