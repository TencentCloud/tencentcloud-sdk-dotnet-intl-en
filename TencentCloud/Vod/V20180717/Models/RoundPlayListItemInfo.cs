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

    public class RoundPlayListItemInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Media file identifier.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// Played audio and video type. Available values:
        /// <li>Transcode: transcoding output. There will be multiple templates for transcoding output, and the Definition field must be specified.</li>
        /// <li>Original: original audio/video.</li>
        /// The format of Type must be HLS format.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioVideoType")]
        public string AudioVideoType{ get; set; }

        /// <summary>
        /// Play program ID, assigned by the system.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemId")]
        public string ItemId{ get; set; }

        /// <summary>
        /// Specify the transcoding template for playback. This parameter is required when AudioVideoType is Transcode.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public long? Definition{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "AudioVideoType", this.AudioVideoType);
            this.SetParamSimple(map, prefix + "ItemId", this.ItemId);
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
        }
    }
}

