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

namespace TencentCloud.Car.V20220110.Models
{
    using System.Collections.Generic;

    public class CreateApplicationProjectRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Project name, which is user-defined.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Bound application ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public string ApplicationId{ get; set; }

        /// <summary>
        /// Concurrency type required for project operation.S1: concurrency for rendering small cloud applications.M1: concurrency for rendering medium cloud applications.L1: concurrency for rendering large cloud applications.L2: concurrency for rendering large cloud applications.XL2: concurrency for rendering extra large cloud applications.MM1_HD: concurrency for performance-based cloud ARM (HD).MM1_FHD: concurrency for performance-based cloud ARM (FHD).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Whether to enable warm-up. The default value is false.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPreload")]
        public bool? IsPreload{ get; set; }

        /// <summary>
        /// Application startup parameters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationParams")]
        public string ApplicationParams{ get; set; }

        /// <summary>
        /// Resolution, in the format of widthxheight, such as 1920x1080.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resolution")]
        public string Resolution{ get; set; }

        /// <summary>
        /// Project type.SHARED: shared by all applications.EXCLUSIVE (default value): dedicated for one application.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectType")]
        public string ProjectType{ get; set; }

        /// <summary>
        /// Frame rate.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FPS")]
        public long? FPS{ get; set; }

        /// <summary>
        /// Waiting time for application pre-launch.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreloadDuration")]
        public string PreloadDuration{ get; set; }

        /// <summary>
        /// Waiting time for reconnection.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReconnectTimeout")]
        public string ReconnectTimeout{ get; set; }

        /// <summary>
        /// Minimum bitrate, in Mbps.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinBitrate")]
        public long? MinBitrate{ get; set; }

        /// <summary>
        /// Maximum bitrate, in Mbps.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxBitrate")]
        public long? MaxBitrate{ get; set; }

        /// <summary>
        /// Upstream audio options.DisableMixIntoStreamPush: not mixing upstream audio in streaming.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamAudioOption")]
        public string UpstreamAudioOption{ get; set; }

        /// <summary>
        /// Video encoding configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoEncodeConfig")]
        public VideoEncodeConfig VideoEncodeConfig{ get; set; }

        /// <summary>
        /// Upper limit of the XR application resolution.If the project concurrency type is L or L2, the upper limit is 5000; if the project concurrency type is XL2, the upper limit is 6000.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("XRMaxWidth")]
        public ulong? XRMaxWidth{ get; set; }

        /// <summary>
        /// ID of the background image COS file.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundImageCOSFileId")]
        public string BackgroundImageCOSFileId{ get; set; }

        /// <summary>
        /// Project category.DESKTOP: desktop (default value).MOBILE: mobile.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectCategory")]
        public string ProjectCategory{ get; set; }

        /// <summary>
        /// Disabled code list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableVideoCodecs")]
        public string[] DisableVideoCodecs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "IsPreload", this.IsPreload);
            this.SetParamSimple(map, prefix + "ApplicationParams", this.ApplicationParams);
            this.SetParamSimple(map, prefix + "Resolution", this.Resolution);
            this.SetParamSimple(map, prefix + "ProjectType", this.ProjectType);
            this.SetParamSimple(map, prefix + "FPS", this.FPS);
            this.SetParamSimple(map, prefix + "PreloadDuration", this.PreloadDuration);
            this.SetParamSimple(map, prefix + "ReconnectTimeout", this.ReconnectTimeout);
            this.SetParamSimple(map, prefix + "MinBitrate", this.MinBitrate);
            this.SetParamSimple(map, prefix + "MaxBitrate", this.MaxBitrate);
            this.SetParamSimple(map, prefix + "UpstreamAudioOption", this.UpstreamAudioOption);
            this.SetParamObj(map, prefix + "VideoEncodeConfig.", this.VideoEncodeConfig);
            this.SetParamSimple(map, prefix + "XRMaxWidth", this.XRMaxWidth);
            this.SetParamSimple(map, prefix + "BackgroundImageCOSFileId", this.BackgroundImageCOSFileId);
            this.SetParamSimple(map, prefix + "ProjectCategory", this.ProjectCategory);
            this.SetParamArraySimple(map, prefix + "DisableVideoCodecs.", this.DisableVideoCodecs);
        }
    }
}

