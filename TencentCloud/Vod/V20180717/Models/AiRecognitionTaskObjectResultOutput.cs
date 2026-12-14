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

    public class AiRecognitionTaskObjectResultOutput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Result set of intelligent object recognition.
        /// <font color=red>Note</font>: This list displays only the first 100 elements at most. To obtain the complete results, get them from the file corresponding to ResultSetFileUrl.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultSet")]
        public AiRecognitionTaskObjectResultItem[] ResultSet{ get; set; }

        /// <summary>
        /// URL of the result set file for intelligent object recognition. The file content is in JSON format, and its data structure is consistent with the ResultSet field. (The file is not stored permanently and will be deleted after the ResultSetFileUrlExpireTime is reached.)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultSetFileUrl")]
        public string ResultSetFileUrl{ get; set; }

        /// <summary>
        /// Expiration time of the URL of the result set file for intelligent object recognition, in [ISO date format](https://www.tencentcloud.com/document/product/266/11732?from_cn_redirect=1#I).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultSetFileUrlExpireTime")]
        public string ResultSetFileUrlExpireTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "ResultSet.", this.ResultSet);
            this.SetParamSimple(map, prefix + "ResultSetFileUrl", this.ResultSetFileUrl);
            this.SetParamSimple(map, prefix + "ResultSetFileUrlExpireTime", this.ResultSetFileUrlExpireTime);
        }
    }
}

