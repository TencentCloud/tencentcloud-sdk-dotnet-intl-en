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

    public class VideoDepthEstimationOutputConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Storage mode. Valid values: Temporary (default, the output is stored temporarily for 7 days and no FileId is returned) and Permanent (the output is written to the media asset library of the current application and a FileId is returned).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageMode")]
        public string StorageMode{ get; set; }

        /// <summary>
        /// <p>Name of the output media asset. This parameter takes effect only when StorageMode is Permanent. If not specified, the default value is depthVideoGenFile.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediaName")]
        public string MediaName{ get; set; }

        /// <summary>
        /// <p>Expiration time of the output media asset, in <a href="https://www.tencentcloud.com/document/product/266/11732?from_cn_redirect=1#I">ISO date format</a>. This parameter takes effect only when StorageMode is Permanent. If not specified, the media asset never expires.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// <p>Whether to retain the audio of the original video. By default, the audio is not retained.</p><p>Valid values:</p><ul><li>ON: Retain the audio</li><li>OFF: Do not retain the audio</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeepAudio")]
        public string KeepAudio{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StorageMode", this.StorageMode);
            this.SetParamSimple(map, prefix + "MediaName", this.MediaName);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "KeepAudio", this.KeepAudio);
        }
    }
}

