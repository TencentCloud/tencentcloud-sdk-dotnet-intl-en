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

    public class MPSOutputFile : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>File type, used to identify the specific returned file in the MPS video processing task execution result.<br>Valid values:<li>AiAnalysis.DeLogo.Video: Video file generated in the smart erasure task, stored in the original file type by default;</li><li>AiAnalysis.DeLogo.OriginSubtitle: Subtitle file extracted from frames in the smart erasure task;</li><li>AiAnalysis.DeLogo.TranslateSubtitle: Translated subtitle file extracted from frames in the smart erasure task.</li><li>MediaProcess.Transcode.Video: Enhanced audio/video file in the audio/video enhancement task, stored in the transcoded file type by default.</li></p><li>AiAnalysis.HorizontalToVerticalTask.Video: Video file generated in the horizontal-to-vertical task, stored in the smart media file type by default.</li><li>AiAnalysis.VideoRemakeTask.Video: Video file generated in the smart deduplication task, stored in the smart media file type by default.</li><li>AiAnalysis.SegmentTask.Video: Video file generated in the smart segmentation task, stored in the smart media file type by default.</li><li>SmartErase.Video: Video file generated in the smart erasure task, stored in the smart media file type by default.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileType")]
        public string FileType{ get; set; }

        /// <summary>
        /// Storage type, indicating the storage type of the result file. Valid values:<li>Permanent: Permanent storage;</li><li>Temporary: Temporary storage.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageMode")]
        public string StorageMode{ get; set; }

        /// <summary>
        /// Media file ID, valid when Type is Permanent, indicating that the result file is stored as a video asset in the VOD platform. The field value is the FileId of the video asset.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// Downloadable Url of the result file.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// Transcoding specification ID, valid when FileType is MediaProcess.Transcode.Video. A value of 0 indicates the original file. 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public string Definition{ get; set; }

        /// <summary>
        /// Expiration time, valid when StorageMode is Temporary, indicating the expiration time of the Url, in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiredTime")]
        public ulong? ExpiredTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileType", this.FileType);
            this.SetParamSimple(map, prefix + "StorageMode", this.StorageMode);
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamSimple(map, prefix + "ExpiredTime", this.ExpiredTime);
        }
    }
}

