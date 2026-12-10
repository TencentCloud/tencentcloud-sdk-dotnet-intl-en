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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class ComposeMediaTaskInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Input media track list, including multiple track information composed of materials such as video, audio, and image.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tracks")]
        public MediaTrack[] Tracks{ get; set; }

        /// <summary>
        /// Canvas used when making video files.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Canvas")]
        public Canvas Canvas{ get; set; }

        /// <summary>
        /// Output media file information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Output")]
        public ComposeMediaOutput Output{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Tracks.", this.Tracks);
            this.SetParamObj(map, prefix + "Canvas.", this.Canvas);
            this.SetParamObj(map, prefix + "Output.", this.Output);
        }
    }
}

