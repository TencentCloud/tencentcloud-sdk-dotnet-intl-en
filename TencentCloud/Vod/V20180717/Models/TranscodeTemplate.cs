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

    public class TranscodeTemplate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Unique identifier of the transcoding template.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public string Definition{ get; set; }

        /// <summary>
        /// <p>Container format. Valid values: mp4, flv, hls, mp3, flac, ogg.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Container")]
        public string Container{ get; set; }

        /// <summary>
        /// <p>Transcoding template name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Template description information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// <p>Template type. Valid values:</p><li>Preset: preset template.</li><li>Custom: custom template.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>Indicates whether to remove video data. Valid values:</p><li>0: Data is reserved.</li><li>1: Data is removed.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoveVideo")]
        public long? RemoveVideo{ get; set; }

        /// <summary>
        /// <p>Indicates whether to remove audio data. Valid values:</p><li>0: Data is reserved;</li><li>1: Data is removed.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoveAudio")]
        public long? RemoveAudio{ get; set; }

        /// <summary>
        /// <p>Video stream configuration parameters. This field is valid only when RemoveVideo is 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoTemplate")]
        public VideoTemplateInfo VideoTemplate{ get; set; }

        /// <summary>
        /// <p>Audio stream configuration parameters. This field is valid only when RemoveAudio is 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioTemplate")]
        public AudioTemplateInfo AudioTemplate{ get; set; }

        /// <summary>
        /// <p>Top Speed Codec transcoding parameters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TEHDConfig")]
        public TEHDConfig TEHDConfig{ get; set; }

        /// <summary>
        /// <p>Audio/video enhancement configurations.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnhanceConfig")]
        public EnhanceConfig EnhanceConfig{ get; set; }

        /// <summary>
        /// <p>Container format filter criteria. Available values:</p><li>Video: video format, a container format that can contain both video and audio streams;</li><li>PureAudio: pure audio format, a container format that can only contain audio streams.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerType")]
        public string ContainerType{ get; set; }

        /// <summary>
        /// <p>Template creation time, in <a href="https://www.tencentcloud.com/document/product/266/11732?from_cn_redirect=1#I">ISO date format</a>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Last template modification time, in <a href="https://www.tencentcloud.com/document/product/266/11732?from_cn_redirect=1#I">ISO date format</a>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>Segment type. It is valid only when Container is hls.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentType")]
        public string SegmentType{ get; set; }

        /// <summary>
        /// <p>Extended parameter.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StdExtInfo")]
        public string StdExtInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamSimple(map, prefix + "Container", this.Container);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "RemoveVideo", this.RemoveVideo);
            this.SetParamSimple(map, prefix + "RemoveAudio", this.RemoveAudio);
            this.SetParamObj(map, prefix + "VideoTemplate.", this.VideoTemplate);
            this.SetParamObj(map, prefix + "AudioTemplate.", this.AudioTemplate);
            this.SetParamObj(map, prefix + "TEHDConfig.", this.TEHDConfig);
            this.SetParamObj(map, prefix + "EnhanceConfig.", this.EnhanceConfig);
            this.SetParamSimple(map, prefix + "ContainerType", this.ContainerType);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "SegmentType", this.SegmentType);
            this.SetParamSimple(map, prefix + "StdExtInfo", this.StdExtInfo);
        }
    }
}

