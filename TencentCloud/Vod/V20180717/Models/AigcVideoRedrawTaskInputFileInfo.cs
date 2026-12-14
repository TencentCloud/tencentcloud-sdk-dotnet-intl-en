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

    public class AigcVideoRedrawTaskInputFileInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Type of the input video file. Valid values: <li>File: VOD media file;</li> <li>Url: Accessible Url;</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>Media file ID, which is the globally unique identifier of the file in VOD. It is assigned by the VOD backend after the upload succeeds. You can obtain this field from the <a href="https://www.tencentcloud.com/document/product/266/7830?from_cn_redirect=1">Video Upload Completion Event Notification</a> or the <a href="https://console.cloud.tencent.com/vod/media">VOD Console</a>. This parameter is valid when Type is File. Note: 1. Images smaller than 10 MB are recommended; 2. Valid image formats: jpeg, jpg, and png.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// <p>Accessible file URL. This parameter is valid when Type is Url. Note: 1. Images smaller than 10 MB are recommended; 2. Valid image formats: jpeg, jpg, and png.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "Url", this.Url);
        }
    }
}

