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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class CLSInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Log topic operation. Options: create, reuse.
        /// Create: Add a log topic. Use TopicName to create a log topic.
        /// reuse: Use an existing log topic and specify it by TopicId.
        /// It is not allowed to use a combination of an existing log topic and a new log set.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicOperation")]
        public string TopicOperation{ get; set; }

        /// <summary>
        /// Logset operation. Options: create, reuse.
        /// create: add a new log set using GroupName.
        /// reuse: utilize an existing logset and specify the logset by GroupId.
        /// It is not allowed to use a combination of an existing log topic and a new log set.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupOperation")]
        public string GroupOperation{ get; set; }

        /// <summary>
        /// Log delivery region
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// Log topic id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// Log topic name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicName")]
        public string TopicName{ get; set; }

        /// <summary>
        /// Logset id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// Log set name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TopicOperation", this.TopicOperation);
            this.SetParamSimple(map, prefix + "GroupOperation", this.GroupOperation);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamSimple(map, prefix + "TopicName", this.TopicName);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
        }
    }
}

