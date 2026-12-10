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

    public class McuLayoutParams : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Layout mode: dynamic layout (1: floating layout (default), 2: screen sharing layout, 3: nine-grid layout), static layout (4: custom layout). supports up to 16 mixed media streams. if the user only sends upstream audio, it will be counted as one stream. in custom layout, if the sub-screen only uses placeholder images, it will also be counted as one stream.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MixLayoutMode")]
        public ulong? MixLayoutMode{ get; set; }

        /// <summary>
        /// Whether to display users who publish only audio. 0: No; 1: Yes. This parameter is valid only if a dynamic layout is used. If you do not pass this parameter, 0 will be used.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PureAudioHoldPlaceMode")]
        public ulong? PureAudioHoldPlaceMode{ get; set; }

        /// <summary>
        /// Valid in custom template. specifies the position of designated user video in mixed display. supports setting up to 16 input streams.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MixLayoutList")]
        public McuLayout[] MixLayoutList{ get; set; }

        /// <summary>
        /// The information of the large video in screen sharing or floating layout mode.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxVideoUser")]
        public MaxVideoUser MaxVideoUser{ get; set; }

        /// <summary>
        /// The image fill mode. This parameter is valid if the layout mode is screen sharing, floating, or grid. `0`: The image will be cropped. `1`: The image will be scaled. `2`: The image will be scaled and there may be black bars.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenderMode")]
        public ulong? RenderMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MixLayoutMode", this.MixLayoutMode);
            this.SetParamSimple(map, prefix + "PureAudioHoldPlaceMode", this.PureAudioHoldPlaceMode);
            this.SetParamArrayObj(map, prefix + "MixLayoutList.", this.MixLayoutList);
            this.SetParamObj(map, prefix + "MaxVideoUser.", this.MaxVideoUser);
            this.SetParamSimple(map, prefix + "RenderMode", this.RenderMode);
        }
    }
}

