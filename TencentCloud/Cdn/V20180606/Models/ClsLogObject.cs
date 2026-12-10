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

namespace TencentCloud.Cdn.V20180606.Models
{
    using System.Collections.Generic;

    public class ClsLogObject : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Topic ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// Topic name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicName")]
        public string TopicName{ get; set; }

        /// <summary>
        /// Log time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timestamp")]
        public string Timestamp{ get; set; }

        /// <summary>
        /// Log content
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// Capture path
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filename")]
        public string Filename{ get; set; }

        /// <summary>
        /// Log source device
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamSimple(map, prefix + "TopicName", this.TopicName);
            this.SetParamSimple(map, prefix + "Timestamp", this.Timestamp);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "Filename", this.Filename);
            this.SetParamSimple(map, prefix + "Source", this.Source);
        }
    }
}

