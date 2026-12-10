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

namespace TencentCloud.Mdl.V20200326.Models
{
    using System.Collections.Generic;

    public class AdBreakSetting : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Advertising type, currently supports L-SQUEEZE
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Format")]
        public string Format{ get; set; }

        /// <summary>
        /// Duration, in milliseconds, requires 1000&lt;duration&lt;=600000 The current accuracy is seconds, which is a multiple of 1000
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public ulong? Duration{ get; set; }

        /// <summary>
        /// AdSource type, supports UPLOAD_CREATIVES
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdSource")]
        public string AdSource{ get; set; }

        /// <summary>
        /// L-type compression recovery configuration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LSqueezeSetting")]
        public LSqueezeSetting LSqueezeSetting{ get; set; }

        /// <summary>
        /// Picture in picture configuration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PipSetting")]
        public PipSetting PipSetting{ get; set; }

        /// <summary>
        /// Circular setting
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BorderFrameSetting")]
        public BorderFrameSetting BorderFrameSetting{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Format", this.Format);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamSimple(map, prefix + "AdSource", this.AdSource);
            this.SetParamObj(map, prefix + "LSqueezeSetting.", this.LSqueezeSetting);
            this.SetParamObj(map, prefix + "PipSetting.", this.PipSetting);
            this.SetParamObj(map, prefix + "BorderFrameSetting.", this.BorderFrameSetting);
        }
    }
}

