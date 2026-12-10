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

namespace TencentCloud.Trtc.V20190722.Models
{
    using System.Collections.Generic;

    public class McuPassThrough : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The payload of the pass-through SEI.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayloadContent")]
        public string PayloadContent{ get; set; }

        /// <summary>
        /// PayloadType of SEI message. valid values: 5, 100-254 (exclusion: 244, which is internal custom timestamp SEI).
        /// Note: some players may not support the standard type with PayloadType 5 and PayloadUuid. recommend using another PayloadType.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayloadType")]
        public ulong? PayloadType{ get; set; }

        /// <summary>
        /// This parameter is required only if `PayloadType` is 5. It must be a 32-character hexadecimal string. If `PayloadType` is not 5, this parameter will be ignored.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayloadUuid")]
        public string PayloadUuid{ get; set; }

        /// <summary>
        /// The SEI sending interval (milliseconds). The default value is 1000.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Interval")]
        public ulong? Interval{ get; set; }

        /// <summary>
        /// Valid values: `1`: SEI is guaranteed when keyframes are sent; `0` (default): SEI is not guaranteed when keyframes are sent.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FollowIdr")]
        public ulong? FollowIdr{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PayloadContent", this.PayloadContent);
            this.SetParamSimple(map, prefix + "PayloadType", this.PayloadType);
            this.SetParamSimple(map, prefix + "PayloadUuid", this.PayloadUuid);
            this.SetParamSimple(map, prefix + "Interval", this.Interval);
            this.SetParamSimple(map, prefix + "FollowIdr", this.FollowIdr);
        }
    }
}

