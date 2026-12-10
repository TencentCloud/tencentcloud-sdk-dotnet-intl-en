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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class ParseLiveStreamProcessNotificationResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Live stream processing result type, including:
        /// <li>AiReviewResult: content moderation result;</li>
        /// <li>AiRecognitionResult: content recognition result;</li>
        /// <li>LiveRecordResult: live streaming result;</li>
        /// <li>AiQualityControlResult: media quality inspection result.</li>
        /// <li>AiAnalysisResult: content analysis result.</li>
        /// <li>AiSmartSubtitleResult: smart subtitle result;</li>
        /// <li>ProcessEof: end of live stream processing.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotificationType")]
        public string NotificationType{ get; set; }

        /// <summary>
        /// Video processing task ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// Error information of live stream processing. Valid when NotificationType is ProcessEof.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessEofInfo")]
        public LiveStreamProcessErrorInfo ProcessEofInfo{ get; set; }

        /// <summary>
        /// Content moderation result. Valid when NotificationType is AiReviewResult.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiReviewResultInfo")]
        public LiveStreamAiReviewResultInfo AiReviewResultInfo{ get; set; }

        /// <summary>
        /// Content recognition result. Valid when NotificationType is AiRecognitionResult.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiRecognitionResultInfo")]
        public LiveStreamAiRecognitionResultInfo AiRecognitionResultInfo{ get; set; }

        /// <summary>
        /// Content analysis result. Valid when NotificationType is AiAnalysisResult.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiAnalysisResultInfo")]
        public LiveStreamAiAnalysisResultInfo AiAnalysisResultInfo{ get; set; }

        /// <summary>
        /// Media quality inspection result. Valid when NotificationType is AiQualityControlResult.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiQualityControlResultInfo")]
        public LiveStreamAiQualityControlResultInfo AiQualityControlResultInfo{ get; set; }

        /// <summary>
        /// Live streaming result is valid when NotificationType is LiveRecordResult.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LiveRecordResultInfo")]
        public LiveStreamRecordResultInfo LiveRecordResultInfo{ get; set; }

        /// <summary>
        /// Smart subtitle result. Valid when NotificationType is AiSmartSubtitleResult.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiSmartSubtitleResultInfo")]
        public LiveStreamAiSmartSubtitleResultInfo AiSmartSubtitleResultInfo{ get; set; }

        /// <summary>
        /// An identifier for deduplication. If there has been a request with the same identifier within the past seven days, an error will be returned for the current request. The maximum length is 50 characters. Leaving it blank or using a null string indicates no deduplication is required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// Source context, which is used to pass through user request information. The callback for task flow status changes will return the value of this field. The maximum length is 1,000 characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionContext")]
        public string SessionContext{ get; set; }

        /// <summary>
        /// - Expiration time: the UNIX Timestamp when the event notification signature expires. - Message notifications from media processing expire after 10 minutes by default. If the time specified by the Timestamp value in a message notification has expired, the notification is deemed invalid, which prevents network replay attacks. - Timestamp is in decimal UNIX Timestamp format, which is the seconds elapsed since January 1, 1970 (UTC/GMT midnight).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timestamp")]
        public long? Timestamp{ get; set; }

        /// <summary>
        /// Event notification security signature. Sign = MD5 (Timestamp + NotifyKey). Note: Media Processing Service concatenates Timestamp and NotifyKey from TaskNotifyConfig as a string and calculates the Sign value through MD5. This value is included in the notification message. Your backend server can verify whether the Sign is correct using the same algorithm, to confirm whether the message is indeed from the Media Processing Service backend.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sign")]
        public string Sign{ get; set; }

        /// <summary>
        /// The unique request ID, generated by the server, will be returned for every request (if the request fails to reach the server for other reasons, the request will not obtain a RequestId). RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NotificationType", this.NotificationType);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamObj(map, prefix + "ProcessEofInfo.", this.ProcessEofInfo);
            this.SetParamObj(map, prefix + "AiReviewResultInfo.", this.AiReviewResultInfo);
            this.SetParamObj(map, prefix + "AiRecognitionResultInfo.", this.AiRecognitionResultInfo);
            this.SetParamObj(map, prefix + "AiAnalysisResultInfo.", this.AiAnalysisResultInfo);
            this.SetParamObj(map, prefix + "AiQualityControlResultInfo.", this.AiQualityControlResultInfo);
            this.SetParamObj(map, prefix + "LiveRecordResultInfo.", this.LiveRecordResultInfo);
            this.SetParamObj(map, prefix + "AiSmartSubtitleResultInfo.", this.AiSmartSubtitleResultInfo);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "SessionContext", this.SessionContext);
            this.SetParamSimple(map, prefix + "Timestamp", this.Timestamp);
            this.SetParamSimple(map, prefix + "Sign", this.Sign);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

