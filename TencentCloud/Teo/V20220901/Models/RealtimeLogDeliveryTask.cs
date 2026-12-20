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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class RealtimeLogDeliveryTask : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ID of the real-time log shipping task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>Name of the real-time log shipping task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskName")]
        public string TaskName{ get; set; }

        /// <summary>
        /// <p>Status of the real-time log shipping task. Valid values: <ul><li>enabled: enabled;</li> <li>disabled: disabled;</li><li>deleted: deleted abnormally. Check whether the push destination can still receive logs normally.</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliveryStatus")]
        public string DeliveryStatus{ get; set; }

        /// <summary>
        /// <p>Type of the real-time log shipping task. Valid values: <ul><li>cls: push to Tencent Cloud CLS;</li> <li>custom_endpoint: push to a custom HTTP(S) address;</li> <li>s3: push to an S3-compatible (compatible with the SigV4 authentication algorithm) object storage address;</li><li>aws_s3: push to an AWS S3 bucket address;</li><li>edgeone_logstore: push to the EdgeOne log store as the data source for <a href="https://www.tencentcloud.com/document/product/1552/124661?from_cn_redirect=1">EdgeOne log analysis</a>.</li><li>log_analysis: push to EdgeOne log analysis.</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public string TaskType{ get; set; }

        /// <summary>
        /// <p>List of entities (L7 domain names or layer-4 proxy instances) corresponding to the real-time log shipping task. Valid value examples: <ul><li>L7 domain name: domain.example.com;</li> <li>Layer-4 proxy instance: sid-2s69eb5wcms7.</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityList")]
        public string[] EntityList{ get; set; }

        /// <summary>
        /// <p>Data shipping type. Valid values: <ul><li>l7-access-logs: L7 access logs;</li><li>application: Layer-4 proxy logs;</li> <li>function: edge function execution logs;</li> <li>web-attack: managed rule logs;</li> <li>domain: site acceleration logs;</li> <li>web-rateLiming: rate limiting and CC attack defense logs;</li><li>web-rule: custom rule logs;</li> <li>web-bot: Bot management logs.</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogType")]
        public string LogType{ get; set; }

        /// <summary>
        /// <p>Data shipping region. Valid values: <ul><li>mainland: within the Chinese mainland;</li> <li>overseas: global (excluding the Chinese mainland).</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// <p>List of preset fields to ship.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fields")]
        public string[] Fields{ get; set; }

        /// <summary>
        /// <p>List of custom fields to ship.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomFields")]
        public CustomField[] CustomFields{ get; set; }

        /// <summary>
        /// <p>List of custom expression fields to ship.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomExpressionFields")]
        public CustomExpressionField[] CustomExpressionFields{ get; set; }

        /// <summary>
        /// <p>Filter criteria for log shipping.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliveryConditions")]
        public DeliveryCondition[] DeliveryConditions{ get; set; }

        /// <summary>
        /// <p>Sampling ratio in per mille. Valid range: 1-1000. For example, 605 indicates a sampling ratio of 60.5%.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sample")]
        public ulong? Sample{ get; set; }

        /// <summary>
        /// <p>Output format of log shipping. If the output parameter is null, the default format is used. The default format logic is as follows: <ul><li>When TaskType is custom_endpoint, the default format is an array of multiple JSON objects, each of which is a log;</li><li>When TaskType is s3, the default format is JSON Lines.</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogFormat")]
        public LogFormat LogFormat{ get; set; }

        /// <summary>
        /// <p>CLS configuration information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CLS")]
        public CLSTopic CLS{ get; set; }

        /// <summary>
        /// <p>Configuration information of the custom HTTP service.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomEndpoint")]
        public CustomEndpoint CustomEndpoint{ get; set; }

        /// <summary>
        /// <p>Configuration information of the S3-compatible object storage (compatible with the SigV4 authentication algorithm).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("S3")]
        public S3 S3{ get; set; }

        /// <summary>
        /// <p>Configuration information of AWS S3 object storage. IAM role authorization is used, eliminating the need for long-term keys. This applies only to AWS native S3.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AWSS3")]
        public AWSS3 AWSS3{ get; set; }

        /// <summary>
        /// <p>Configuration information for shipping to the EdgeOne log store. Returned only for tasks with TaskType = edgeone_logstore or TaskType = log_analysis.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogStoreDeliveryInfo")]
        public LogStoreDeliveryInfo LogStoreDeliveryInfo{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Update time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "TaskName", this.TaskName);
            this.SetParamSimple(map, prefix + "DeliveryStatus", this.DeliveryStatus);
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamArraySimple(map, prefix + "EntityList.", this.EntityList);
            this.SetParamSimple(map, prefix + "LogType", this.LogType);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamArraySimple(map, prefix + "Fields.", this.Fields);
            this.SetParamArrayObj(map, prefix + "CustomFields.", this.CustomFields);
            this.SetParamArrayObj(map, prefix + "CustomExpressionFields.", this.CustomExpressionFields);
            this.SetParamArrayObj(map, prefix + "DeliveryConditions.", this.DeliveryConditions);
            this.SetParamSimple(map, prefix + "Sample", this.Sample);
            this.SetParamObj(map, prefix + "LogFormat.", this.LogFormat);
            this.SetParamObj(map, prefix + "CLS.", this.CLS);
            this.SetParamObj(map, prefix + "CustomEndpoint.", this.CustomEndpoint);
            this.SetParamObj(map, prefix + "S3.", this.S3);
            this.SetParamObj(map, prefix + "AWSS3.", this.AWSS3);
            this.SetParamObj(map, prefix + "LogStoreDeliveryInfo.", this.LogStoreDeliveryInfo);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

